import Foundation
import AVFoundation
import UIKit

class AnimationFileResizer: ObservableObject {
    static let shared = AnimationFileResizer()
    
    @Published var isResizing = false
    @Published var resizeProgress: Double = 0.0
    @Published var currentFile: String = ""
    
    private let targetSize = CGSize(width: 32, height: 32)
    private let outputDirectory = "ResizedAnimations"
    
    private init() {}
    
    deinit {
        cleanup()
    }
    
    func cleanup() {
        isResizing = false
        resizeProgress = 0.0
        currentFile = ""
        print("DEBUG: Cleaned up AnimationFileResizer")
    }
    
    // MARK: - Resize Methods
    
    func resizeAnimationFile(_ fileName: String) async -> Bool {
        await MainActor.run {
            isResizing = true
            currentFile = fileName
            resizeProgress = 0.0
        }
        
        guard let inputURL = getVideoURL(for: fileName) else {
            print("❌ Could not find file: \(fileName)")
            await MainActor.run {
                isResizing = false
            }
            return false
        }
        
        do {
            // Create output directory
            let documentsPath = FileManager.default.urls(for: .documentDirectory, in: .userDomainMask).first!
            let outputDir = documentsPath.appendingPathComponent(outputDirectory)
            
            try FileManager.default.createDirectory(at: outputDir, withIntermediateDirectories: true)
            
            let outputURL = outputDir.appendingPathComponent("\(fileName)_32x32.mp4")
            
            // Remove existing output file
            if FileManager.default.fileExists(atPath: outputURL.path) {
                try FileManager.default.removeItem(at: outputURL)
            }
            
            // Use the new async resize function
            let success = await resizeVideo(inputURL: inputURL, outputURL: outputURL, presetName: AVAssetExportPresetHighestQuality)
            
            await MainActor.run {
                isResizing = false
                if success {
                    resizeProgress = 1.0
                }
            }
            
            return success
            
        } catch {
            print("❌ Error resizing \(fileName): \(error.localizedDescription)")
            await MainActor.run {
                isResizing = false
            }
            return false
        }
    }
    
    func resizeAllInvalidFiles() async {
        let validator = AnimationFileValidator.shared
        let invalidFiles = validator.getInvalidFiles()
        
        if invalidFiles.isEmpty {
            print("✅ No files need resizing!")
            return
        }
        
        print("🔄 Starting resize of \(invalidFiles.count) files...")
        
        var successCount = 0
        var failureCount = 0
        
        for (index, result) in invalidFiles.enumerated() {
            print("\n📝 Processing \(index + 1)/\(invalidFiles.count): \(result.fileName)")
            
            let success = await resizeAnimationFile(result.fileName)
            
            if success {
                successCount += 1
            } else {
                failureCount += 1
            }
            
            // Small delay between files
            try? await Task.sleep(nanoseconds: 500_000_000) // 0.5 seconds
        }
        
        print("\n📊 Resize Complete!")
        print("✅ Successful: \(successCount)")
        print("❌ Failed: \(failureCount)")
        print("📁 Check Documents/\(outputDirectory) for resized files")
    }
    
    // MARK: - Helper Methods
    
    private func getVideoURL(for fileName: String) -> URL? {
        // Try Resources/MP4s directory first
        if let url = Bundle.main.url(forResource: fileName, withExtension: "mp4", subdirectory: "Resources/MP4s") {
            return url
        }
        
        // Try Idles subdirectory
        if let url = Bundle.main.url(forResource: fileName, withExtension: "mp4", subdirectory: "Resources/MP4s/Idles") {
            return url
        }
        
        // Try Laser_Interactions subdirectory
        if let url = Bundle.main.url(forResource: fileName, withExtension: "mp4", subdirectory: "Resources/MP4s/Laser_Interactions") {
            return url
        }
        
        // Try root bundle directory
        if let url = Bundle.main.url(forResource: fileName, withExtension: "mp4") {
            return url
        }
        
        return nil
    }
    
    private func formatFileSize(_ bytes: Int64) -> String {
        let formatter = ByteCountFormatter()
        formatter.allowedUnits = [.useKB, .useMB]
        formatter.countStyle = .file
        return formatter.string(fromByteCount: bytes)
    }
    
    // MARK: - Public Interface
    
    func getResizedFilesDirectory() -> URL? {
        let documentsPath = FileManager.default.urls(for: .documentDirectory, in: .userDomainMask).first!
        let outputDir = documentsPath.appendingPathComponent(outputDirectory)
        
        if FileManager.default.fileExists(atPath: outputDir.path) {
            return outputDir
        }
        return nil
    }
    
    func listResizedFiles() -> [String] {
        guard let outputDir = getResizedFilesDirectory() else { return [] }
        
        do {
            let files = try FileManager.default.contentsOfDirectory(at: outputDir, includingPropertiesForKeys: nil)
            return files.map { $0.lastPathComponent }
        } catch {
            print("❌ Error listing resized files: \(error)")
            return []
        }
    }
    
    private func resizeVideo(inputURL: URL, outputURL: URL, presetName: String) async -> Bool {
        do {
            // Create asset from URL
            let asset = AVURLAsset(url: inputURL)
            
            // Create export session
            guard let exportSession = AVAssetExportSession(asset: asset, presetName: presetName) else {
                print("ERROR: Failed to create export session")
                return false
            }
            
            // Configure export session
            exportSession.outputURL = outputURL
            exportSession.outputFileType = .mp4
            exportSession.shouldOptimizeForNetworkUse = true
            
            // Create video composition for resizing
            let videoComposition = AVMutableVideoComposition()
            videoComposition.renderSize = targetSize
            videoComposition.frameDuration = CMTime(value: 1, timescale: 30) // 30 FPS
            
            // Get video track
            let videoTracks = try await asset.loadTracks(withMediaType: .video)
            guard let videoTrack = videoTracks.first else {
                print("ERROR: No video track found")
                return false
            }
            
            // Create instruction
            let instruction = AVMutableVideoCompositionInstruction()
            instruction.timeRange = CMTimeRange(start: .zero, duration: try await asset.load(.duration))
            
            let layerInstruction = AVMutableVideoCompositionLayerInstruction(assetTrack: videoTrack)
            
            // Calculate transform for resizing
            let originalSize = try await videoTrack.load(.naturalSize)
            let scaleX = targetSize.width / originalSize.width
            let scaleY = targetSize.height / originalSize.height
            let scale = min(scaleX, scaleY) // Maintain aspect ratio
            
            let transform = CGAffineTransform(scaleX: scale, y: scale)
            layerInstruction.setTransform(transform, at: .zero)
            
            instruction.layerInstructions = [layerInstruction]
            videoComposition.instructions = [instruction]
            
            exportSession.videoComposition = videoComposition
            
            // Use the modern async export API for iOS 18+
            if #available(iOS 18.0, *) {
                do {
                    try await exportSession.export(to: outputURL, as: .mp4)
                    print("SUCCESS: Video exported successfully to \(outputURL)")
                    return true
                } catch {
                    print("ERROR: Export failed: \(error.localizedDescription)")
                    return false
                }
            } else {
                // Fallback for older iOS versions using the traditional approach
                return await withCheckedContinuation { continuation in
                    // Note: This is a known limitation with AVAssetExportSession and @Sendable closures
                    // The exportSession is guaranteed to be valid during the export process
                    exportSession.exportAsynchronously {
                        let status = exportSession.status
                        let error = exportSession.error
                        
                        switch status {
                        case .completed:
                            print("SUCCESS: Video exported successfully to \(outputURL)")
                            continuation.resume(returning: true)
                        case .failed:
                            if let error = error {
                                print("ERROR: Export failed: \(error.localizedDescription)")
                            } else {
                                print("ERROR: Export failed with unknown error")
                            }
                            continuation.resume(returning: false)
                        case .cancelled:
                            print("ERROR: Export was cancelled")
                            continuation.resume(returning: false)
                        default:
                            print("ERROR: Export failed with status: \(status.rawValue)")
                            continuation.resume(returning: false)
                        }
                    }
                }
            }
        } catch {
            print("ERROR: Error resizing video: \(error.localizedDescription)")
            return false
        }
    }
} 