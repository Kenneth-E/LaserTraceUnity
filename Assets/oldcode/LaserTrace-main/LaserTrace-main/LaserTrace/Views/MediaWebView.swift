import SwiftUI
import WebKit
import AVKit

// MARK: - MediaWebView
struct MediaWebView: UIViewRepresentable {
    let mediaName: String
    let position: Position?
    let rotation: Angle?
    let mirroring: (horizontal: CGFloat, vertical: CGFloat)?
    
    init(mediaName: String, position: Position? = nil, rotation: Angle? = nil, mirroring: (horizontal: CGFloat, vertical: CGFloat)? = nil) {
        self.mediaName = mediaName
        self.position = position
        self.rotation = rotation
        self.mirroring = mirroring
    }
    
    func makeUIView(context: Context) -> WKWebView {
        if let position = position {
            return createPositionSpecificWebView(for: mediaName, at: position)
                        } else {
            return createStandardWebView(for: mediaName)
                        }
                    }
    
    func updateUIView(_ webView: WKWebView, context: Context) {
        updatePlayerLayerFrame(for: mediaName, in: webView)
                }
                
    // MARK: - Private Methods
    private func createPositionSpecificWebView(for mediaName: String, at position: Position) -> WKWebView {
        if MediaWebViewCache.shared.validateAndPlayVideo(mediaName) {
            let webView = MediaWebViewCache.shared.getIdleWebView(for: mediaName, at: position)
            applyTransformationsAndStartPlayback(for: mediaName, at: position)
                return webView
            } else {
            return createEmptyWebView()
        }
    }
    
    private func createStandardWebView(for mediaName: String) -> WKWebView {
        if let position = position {
            return createLaserWebView(for: mediaName, at: position)
                            } else {
            return createRegularWebView(for: mediaName)
                        }
                    }
                    
    private func createLaserWebView(for mediaName: String, at position: Position) -> WKWebView {
        if MediaWebViewCache.shared.validateAndPlayVideo(mediaName) {
            let webView = MediaWebViewCache.shared.getLaserWebView(for: mediaName, at: position)
            applyTransformationsAndStartPlayback(for: mediaName, at: position)
                    return webView
                } else {
            return createEmptyWebView()
        }
    }
    
    private func createRegularWebView(for mediaName: String) -> WKWebView {
                if MediaWebViewCache.shared.validateAndPlayVideo(mediaName) {
                    let webView = MediaWebViewCache.shared.getWebView(for: mediaName)
            applyTransformationsAndStartPlayback(for: mediaName)
            return webView
        } else {
            return createEmptyWebView()
        }
    }
    
    private func applyTransformationsAndStartPlayback(for mediaName: String, at position: Position? = nil) {
                    if let rotation = rotation, let mirroring = mirroring {
                        MediaWebViewCache.shared.ensurePlayerLayerReadyAndApplyTransformations(
                            to: mediaName,
                            rotation: rotation,
                            mirroring: mirroring
                        )
                    }
                    
                    if let playerLayer = MediaWebViewCache.shared.getPlayerLayer(for: mediaName) {
            let positionText = position != nil ? " at position \(position!.row),\(position!.col)" : ""
            print("DEBUG: Player layer for \(mediaName)\(positionText) - frame: \(playerLayer.frame), isHidden: \(playerLayer.isHidden), opacity: \(playerLayer.opacity)")
                        
                        if let player = MediaWebViewCache.shared.getVideoPlayer(for: mediaName) {
                            if player.rate == 0 {
                    let positionText = position != nil ? " at position \(position!.row),\(position!.col)" : ""
                    print("DEBUG: Starting playback for \(mediaName)\(positionText)")
                                player.play()
                            } else {
                    let positionText = position != nil ? " at position \(position!.row),\(position!.col)" : ""
                    print("DEBUG: Video \(mediaName)\(positionText) is already playing")
                }
            }
        }
    }
    
    private func updatePlayerLayerFrame(for mediaName: String, in webView: WKWebView) {
            if let playerLayer = MediaWebViewCache.shared.getPlayerLayer(for: mediaName) {
                if webView.bounds.width == 0 || webView.bounds.height == 0 {
                    webView.frame = CGRect(origin: .zero, size: CGSize(width: 32, height: 32))
                }
                
                if playerLayer.frame != webView.bounds {
                    playerLayer.frame = webView.bounds
                }
                
                if playerLayer.frame.width == 0 || playerLayer.frame.height == 0 {
                    let cellSize = CGSize(width: 32, height: 32)
                    playerLayer.frame = CGRect(origin: .zero, size: cellSize)
                }
            }
    }
    
    private func createEmptyWebView() -> WKWebView {
        let configuration = WKWebViewConfiguration()
        configuration.websiteDataStore = WKWebsiteDataStore.nonPersistent()
        let webView = WKWebView(frame: .zero, configuration: configuration)
        webView.backgroundColor = .black
        webView.isOpaque = false
        return webView
    }
}

// MARK: - BackgroundMediaWebView
struct BackgroundMediaWebView: UIViewRepresentable {
    let mediaName: String
    
    func makeUIView(context: Context) -> WKWebView {
        return MediaWebViewCache.shared.getBackgroundWebView(for: mediaName)
    }
    
    func updateUIView(_ webView: WKWebView, context: Context) {
        // No need to reload as we're using cached webviews
    }
}

// MARK: - MediaWebView Extensions
extension MediaWebView {
    static func preloadMedia() {
        VideoPreloader.shared.preloadMedia(named: "Teleporter")
        VideoPreloader.shared.preloadBackgroundMedia(named: "Background_Gameplay")
        VideoPreloader.shared.preloadBackgroundMedia(named: "Background_Menu")
    }
} 
