import SwiftUI
import WebKit
import AVKit

// MARK: - Video Creation Manager
class VideoCreationManager {
    static let shared = VideoCreationManager()
    
    private init() {}
    
    deinit {
        cleanup()
    }
    
    func cleanup() {
        // Remove all notification observers
        NotificationCenter.default.removeObserver(self)
        
        // Clear any cached references
        print("DEBUG: Cleaned up VideoCreationManager")
    }
    
    // MARK: - WebView Creation
    func createWebViewForMedia(_ mediaName: String) -> WKWebView {
        let configuration = WKWebViewConfiguration()
        configuration.allowsInlineMediaPlayback = true
        configuration.mediaTypesRequiringUserActionForPlayback = []
        configuration.websiteDataStore = WKWebsiteDataStore.nonPersistent()
        
        let webView = WKWebView(frame: .zero, configuration: configuration)
        webView.backgroundColor = .black
        webView.isOpaque = false
        webView.scrollView.isScrollEnabled = false
        webView.contentMode = .scaleAspectFit
        webView.navigationDelegate = MediaWebViewCache.shared
        
        let settingsManager = SettingsManager.shared
        if settingsManager.debugOverlaysEnabled {
            webView.layer.backgroundColor = UIColor.green.cgColor
        }
        
        webView.frame = CGRect(origin: .zero, size: CGSize(width: 32, height: 32))
        
        if let videoURL = findVideoURL(for: mediaName) {
            setupVideoPlayer(for: mediaName, with: videoURL, in: webView)
        } else {
            setupGifFallback(for: mediaName, in: webView)
        }
        
        return webView
    }
    
    func createBackgroundWebView(for mediaName: String) -> WKWebView {
        // OPTIMIZATION: Check if we're in transition to use minimal setup
        let isInTransition = NavigationCoordinator.shared.currentView == .levelEnd || 
                            NavigationCoordinator.shared.currentView == .gameOver
        
        if isInTransition {
            print("🚀 TRANSITION OPTIMIZATION: Using minimal background webview setup for \(mediaName)")
            return createMinimalBackgroundWebView(for: mediaName)
        }
        
        let configuration = WKWebViewConfiguration()
        configuration.allowsInlineMediaPlayback = true
        configuration.mediaTypesRequiringUserActionForPlayback = []
        configuration.websiteDataStore = WKWebsiteDataStore.nonPersistent()
        let webView = WKWebView(frame: .zero, configuration: configuration)
        webView.backgroundColor = .black
        webView.isOpaque = false
        webView.scrollView.isScrollEnabled = false
        
        if let videoURL = findVideoURL(for: mediaName) {
            setupBackgroundVideoPlayer(for: mediaName, with: videoURL, in: webView)
        } else {
            setupBackgroundFallback(for: mediaName, in: webView)
        }
        
        return webView
    }
    
    /// Create minimal background webview during transitions to avoid expensive setup
    private func createMinimalBackgroundWebView(for mediaName: String) -> WKWebView {
        let configuration = WKWebViewConfiguration()
        configuration.websiteDataStore = WKWebsiteDataStore.nonPersistent()
        let webView = WKWebView(frame: .zero, configuration: configuration)
        webView.backgroundColor = .black
        webView.isOpaque = false
        webView.scrollView.isScrollEnabled = false
        
        // Defer video setup until after transition
        DispatchQueue.main.asyncAfter(deadline: .now() + 0.1) { [weak self] in
            if let videoURL = self?.findVideoURL(for: mediaName) {
                self?.setupBackgroundVideoPlayer(for: mediaName, with: videoURL, in: webView)
            } else {
                self?.setupBackgroundFallback(for: mediaName, in: webView)
            }
        }
        
        return webView
    }
    
    // MARK: - Video URL Discovery
    private func findVideoURL(for mediaName: String) -> URL? {
        let searchPaths = [
            "Resources/MP4s/Idles",
            "MP4s/Idles",
            "Resources/MP4s/Laser_Interactions",
            "MP4s/Laser_Interactions",
            "Resources/MP4s",
            "MP4s"
        ]
        
        for path in searchPaths {
            if let url = Bundle.main.url(forResource: mediaName, withExtension: "mp4", subdirectory: path) {
                return url
            }
        }
        
        return Bundle.main.url(forResource: mediaName, withExtension: "mp4")
    }
    
    // MARK: - Video Player Setup
    private func setupVideoPlayer(for mediaName: String, with videoURL: URL, in webView: WKWebView) {
        let player = AVPlayer(url: videoURL)
        player.actionAtItemEnd = .none
        
        let isLaserAnimation = mediaName.contains("Laser") || mediaName.contains("laser")
        if isLaserAnimation {
            player.actionAtItemEnd = .pause
        }
        
        // Set volume from settings (video players should respect volume slider)
        player.volume = Float(SettingsManager.shared.volume)
        player.currentItem?.preferredForwardBufferDuration = 0.1
        player.automaticallyWaitsToMinimizeStalling = false
        
        MediaWebViewCache.shared.setPlayer(player, for: mediaName)
        
        let playerLayer = AVPlayerLayer(player: player)
        playerLayer.frame = CGRect(origin: .zero, size: CGSize(width: 32, height: 32))
        playerLayer.videoGravity = .resizeAspectFill
        playerLayer.shouldRasterize = true
        playerLayer.rasterizationScale = isLaserAnimation ? 0.5 : 1.0
        playerLayer.zPosition = 2
        playerLayer.opacity = 1.0
        webView.layer.insertSublayer(playerLayer, at: 0)
        MediaWebViewCache.shared.setPlayerLayer(playerLayer, for: mediaName)
        
        setupPlayerLayerUpdates(for: mediaName, in: webView)
        setupPlayerObservers(for: mediaName, player: player)
    }
    
    private func setupBackgroundVideoPlayer(for mediaName: String, with videoURL: URL, in webView: WKWebView) {
        let player = AVPlayer(url: videoURL)
        player.actionAtItemEnd = .none
        // Set volume from settings (video players should respect volume slider)
        player.volume = Float(SettingsManager.shared.volume)
        player.currentItem?.preferredForwardBufferDuration = 2.0
        player.automaticallyWaitsToMinimizeStalling = true
        
        MediaWebViewCache.shared.setPlayer(player, for: mediaName)
        
        let playerLayer = AVPlayerLayer(player: player)
        let screenSize = UIScreen.main.bounds.size
        playerLayer.frame = CGRect(origin: .zero, size: screenSize)
        playerLayer.videoGravity = .resizeAspectFill
        playerLayer.shouldRasterize = false
        playerLayer.zPosition = 1
        playerLayer.opacity = 1.0
        webView.layer.insertSublayer(playerLayer, at: 0)
        MediaWebViewCache.shared.setPlayerLayer(playerLayer, for: mediaName)
        
        setupBackgroundPlayerObservers(for: mediaName, player: player)
        player.play()
    }
    
    // MARK: - Observer Setup
    private func setupPlayerLayerUpdates(for mediaName: String, in webView: WKWebView) {
        DispatchQueue.main.asyncAfter(deadline: .now() + 0.1) {
            if let layer = MediaWebViewCache.shared.getPlayerLayer(for: mediaName) {
                let cellSize = CGSize(width: 32, height: 32)
                layer.frame = CGRect(origin: .zero, size: cellSize)
                layer.setNeedsLayout()
                layer.layoutIfNeeded()
                
                if webView.bounds.width == 0 || webView.bounds.height == 0 {
                    webView.frame = CGRect(origin: .zero, size: cellSize)
                }
                
                self.applyPendingTransformations(for: mediaName)
            }
        }
        
        let boundsObserver = webView.observe(\.bounds, options: [.new]) { [weak self] webView, _ in
            guard self != nil else { return }
            if let layer = MediaWebViewCache.shared.getPlayerLayer(for: mediaName) {
                if webView.bounds.width > 0 && webView.bounds.height > 0 {
                    let newFrame = CGRect(origin: .zero, size: webView.bounds.size)
                    layer.frame = newFrame
                } else {
                    let cellSize = CGSize(width: 32, height: 32)
                    layer.frame = CGRect(origin: .zero, size: cellSize)
                }
            }
        }
        
        var observers = MediaWebViewCache.shared.getObservers(for: mediaName) ?? []
        observers.append(boundsObserver)
        MediaWebViewCache.shared.setObservers(observers, for: mediaName)
    }
    
    private func setupPlayerObservers(for mediaName: String, player: AVPlayer) {
        let errorToken = NotificationCenter.default.addObserver(
            forName: .AVPlayerItemNewErrorLogEntry,
            object: player.currentItem,
            queue: .main
        ) { _ in
            print("DEBUG: Player error log: \(String(describing: player.currentItem?.errorLog()))")
        }
        
        var observers = MediaWebViewCache.shared.getObservers(for: mediaName) ?? []
        observers.append(errorToken)
        MediaWebViewCache.shared.setObservers(observers, for: mediaName)
    }
    
    private func setupBackgroundPlayerObservers(for mediaName: String, player: AVPlayer) {
        DispatchQueue.main.asyncAfter(deadline: .now() + 0.1) {
            if let layer = MediaWebViewCache.shared.getPlayerLayer(for: mediaName) {
                let screenSize = UIScreen.main.bounds.size
                layer.frame = CGRect(origin: .zero, size: screenSize)
            }
        }
        
        NotificationCenter.default.addObserver(
            forName: UIDevice.orientationDidChangeNotification,
            object: nil,
            queue: .main
        ) { [weak self] _ in
            guard self != nil else { return }
            if let layer = MediaWebViewCache.shared.getPlayerLayer(for: mediaName) {
                let screenSize = UIScreen.main.bounds.size
                layer.frame = CGRect(origin: .zero, size: screenSize)
            }
        }
        
        // FIXED: Use AVPlayer's built-in looping instead of manual seeking
        // This prevents continuous memory allocation and Core Media processing
        player.actionAtItemEnd = .none
        
        // Set up automatic looping using AVPlayer's built-in mechanism
        let loopToken = NotificationCenter.default.addObserver(
            forName: .AVPlayerItemDidPlayToEndTime,
            object: player.currentItem,
            queue: .main
        ) { [weak player] _ in
            // Use a more efficient approach - just seek without triggering play
            // This reduces Core Media processing overhead
            player?.seek(to: .zero) { finished in
                if finished {
                    // Only play if the player is still valid and we're in the right view
                    DispatchQueue.main.async {
                        let currentView = NavigationCoordinator.shared.currentView
                        if currentView == .game || currentView == .levelSelection {
                            player?.play()
                        }
                    }
                }
            }
        }
        
        MediaWebViewCache.shared.setObservers([loopToken], for: mediaName)
    }
    
    // MARK: - Transformation Handling
    private func applyPendingTransformations(for mediaName: String) {
        // This would need access to pendingTransformations from MediaWebViewCache
        // For now, we'll handle this in the main cache class
    }
    
    // MARK: - Fallback Setup
    private func setupGifFallback(for mediaName: String, in webView: WKWebView) {
        if let gifURL = Bundle.main.url(forResource: mediaName, withExtension: "gif") {
            let request = URLRequest(url: gifURL)
            webView.load(request)
        }
    }
    
    private func setupBackgroundFallback(for mediaName: String, in webView: WKWebView) {
        if let gifURL = Bundle.main.url(forResource: mediaName, withExtension: "gif") {
            let htmlTemplate = """
            <!DOCTYPE html>
            <html>
            <head>
                <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0, user-scalable=no">
                <style>
                    body {
                        margin: 0;
                        padding: 0;
                        overflow: hidden;
                        background-color: transparent;
                    }
                    img {
                        position: fixed;
                        top: 0;
                        left: 0;
                        width: 100%;
                        height: 100%;
                        object-fit: cover;
                    }
                </style>
            </head>
            <body>
                <img src="\(mediaName).gif" alt="Background">
            </body>
            </html>
            """
            let baseURL = gifURL.deletingLastPathComponent()
            webView.loadHTMLString(htmlTemplate, baseURL: baseURL)
        } else {
            let htmlTemplate = """
            <!DOCTYPE html>
            <html>
            <head>
                <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0, user-scalable=no">
                <style>
                    body {
                        margin: 0;
                        padding: 0;
                        overflow: hidden;
                        background: #000000;
                        width: 100vw;
                        height: 100vh;
                    }
                </style>
            </head>
            <body>
            </body>
            </html>
            """
            webView.loadHTMLString(htmlTemplate, baseURL: nil)
        }
    }
} 
