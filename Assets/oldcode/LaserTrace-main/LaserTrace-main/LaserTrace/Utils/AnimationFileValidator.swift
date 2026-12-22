import SwiftUI
import AVFoundation
import Foundation

class AnimationFileValidator: ObservableObject {
    static let shared = AnimationFileValidator()
    
    @Published var validationResults: [String: ValidationResult] = [:]
    
    // Expected dimensions for different animation types
    private let expectedCellSize: CGSize = CGSize(width: 40, height: 40)
    private let expectedVideoSize: CGSize = CGSize(width: 32, height: 32) // Slightly smaller for padding
    
    struct ValidationResult {
        let fileName: String
        let actualSize: CGSize
        let expectedSize: CGSize
        let isValid: Bool
        let fileType: String
        let fileSize: Int64
        let duration: Double?
        let error: String?
    }
    
    private init() {}
    
    deinit {
        cleanup()
    }
    
    func cleanup() {
        validationResults.removeAll()
        print("DEBUG: Cleaned up AnimationFileValidator")
    }
    
    // MARK: - Validation Methods
    
    func validateAllAnimationFiles() async {
        validationResults.removeAll()
        
        // Validate idle animations
        await validateIdleAnimations()
        
        // Validate laser animations
        await validateLaserAnimations()
        
        // Validate teleporter animations
        await validateTeleporterAnimations()
        
        printValidationReport()
    }
    
    private func validateIdleAnimations() async {
        let idleAnimations = [
            "Bumper_Idle",
            "Tunnel_Idle", 
            "Rotator_Idle",
            "Splitter_Idle",
            "Directional_Bumper_Idle",
            "Grid_Cell_Start_Idle",
            "Grid_Cell_Edge_Idle",
            "Block_Idle",
            "Activated_Bumper_Idle2",
            "Activated_Bumper_(Inactive_Idle)"
        ]
        
        for animation in idleAnimations {
            await validateVideoFile(named: animation, category: "Idle")
        }
    }
    
    private func validateLaserAnimations() async {
        let laserAnimations = [
            "(6)Bumper_Laser",
            "(6)Tunnel_Laser_Pass_UPSCALE",
            "(6)Rotator_Laser",
            "(6)Splitter_Laser",
            "(6)Directional_Bumper_Laser_(Reflect)",
            "(6)Directional_Bumper_Laser_(Pass)",
            "(6)Grid_Cell_Start_Laser",
            "(6)Grid_Cell_Edge_Laser",
            "(6)Grid_Cell_Center_Laser",
            "(6)Block_Laser",
            "(6)Activated_Bumper_Laser_(Active)",
            "(6)Activated_Bumper_1_Laser(Pass)",
            "(6)Teleporter_Laser_In"
        ]
        
        for animation in laserAnimations {
            await validateVideoFile(named: animation, category: "Laser")
        }
    }
    
    private func validateTeleporterAnimations() async {
        let teleporterAnimations = [
            "Blue_Teleporter",
            "Lemon_Teleporter",
            "Lime_Teleporter",
            "Pink_Teleporter",
            "Purple_Teleporter"
        ]
        
        for animation in teleporterAnimations {
            await validateVideoFile(named: animation, category: "Teleporter")
        }
    }
    
    private func validateVideoFile(named fileName: String, category: String) async {
        guard let videoURL = getVideoURL(for: fileName) else {
            let result = ValidationResult(
                fileName: fileName,
                actualSize: .zero,
                expectedSize: expectedVideoSize,
                isValid: false,
                fileType: "MP4",
                fileSize: 0,
                duration: nil,
                error: "File not found"
            )
            validationResults[fileName] = result
            return
        }
        
        do {
            let asset = AVURLAsset(url: videoURL)
            let tracks = try await asset.loadTracks(withMediaType: .video)
            
            guard let videoTrack = tracks.first else {
                let result = ValidationResult(
                    fileName: fileName,
                    actualSize: .zero,
                    expectedSize: expectedVideoSize,
                    isValid: false,
                    fileType: "MP4",
                    fileSize: getFileSize(url: videoURL),
                    duration: nil,
                    error: "No video track found"
                )
                validationResults[fileName] = result
                return
            }
            
            let size = try await videoTrack.load(.naturalSize)
            let duration = try await asset.load(.duration)
            let durationSeconds = CMTimeGetSeconds(duration)
            
            let isValid = size.width == expectedVideoSize.width && size.height == expectedVideoSize.height
            
            let result = ValidationResult(
                fileName: fileName,
                actualSize: size,
                expectedSize: expectedVideoSize,
                isValid: isValid,
                fileType: "MP4",
                fileSize: getFileSize(url: videoURL),
                duration: durationSeconds,
                error: isValid ? nil : "Size mismatch"
            )
            
            validationResults[fileName] = result
            
        } catch {
            let result = ValidationResult(
                fileName: fileName,
                actualSize: .zero,
                expectedSize: expectedVideoSize,
                isValid: false,
                fileType: "MP4",
                fileSize: getFileSize(url: videoURL),
                duration: nil,
                error: error.localizedDescription
            )
            validationResults[fileName] = result
        }
    }
    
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
    
    private func getFileSize(url: URL) -> Int64 {
        do {
            let attributes = try FileManager.default.attributesOfItem(atPath: url.path)
            return attributes[.size] as? Int64 ?? 0
        } catch {
            return 0
        }
    }
    
    // MARK: - Reporting
    
    private func printValidationReport() {
        print("\n=== ANIMATION FILE VALIDATION REPORT ===")
        
        let validFiles = validationResults.values.filter { $0.isValid }
        let invalidFiles = validationResults.values.filter { !$0.isValid }
        
        print("✅ Valid Files: \(validFiles.count)")
        print("❌ Invalid Files: \(invalidFiles.count)")
        print("📊 Total Files: \(validationResults.count)")
        
        if !invalidFiles.isEmpty {
            print("\n❌ INVALID FILES:")
            for result in invalidFiles {
                print("  • \(result.fileName)")
                print("    Expected: \(result.expectedSize.width)x\(result.expectedSize.height)")
                print("    Actual: \(result.actualSize.width)x\(result.actualSize.height)")
                print("    Error: \(result.error ?? "Unknown")")
                print("    Size: \(formatFileSize(result.fileSize))")
                if let duration = result.duration {
                    print("    Duration: \(String(format: "%.2f", duration))s")
                }
                print()
            }
        }
        
        print("\n✅ VALID FILES:")
        for result in validFiles {
            print("  • \(result.fileName) (\(result.actualSize.width)x\(result.actualSize.height))")
        }
        
        print("\n=== END VALIDATION REPORT ===\n")
    }
    
    private func formatFileSize(_ bytes: Int64) -> String {
        let formatter = ByteCountFormatter()
        formatter.allowedUnits = [.useKB, .useMB]
        formatter.countStyle = .file
        return formatter.string(fromByteCount: bytes)
    }
    
    // MARK: - Public Interface
    
    func getValidationResults() -> [ValidationResult] {
        return Array(validationResults.values)
    }
    
    func getInvalidFiles() -> [ValidationResult] {
        return validationResults.values.filter { !$0.isValid }
    }
    
    func getValidFiles() -> [ValidationResult] {
        return validationResults.values.filter { $0.isValid }
    }
    
    func isFileValid(_ fileName: String) -> Bool {
        return validationResults[fileName]?.isValid ?? false
    }
} 
