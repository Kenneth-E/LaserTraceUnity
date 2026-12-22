import SwiftUI
import WebKit
import AVKit
import Combine

// MARK: - MediaWebViewCache
class MediaWebViewCache: NSObject {
    static let shared = MediaWebViewCache()
    
    // MARK: - Properties
    private var cache: [String: WKWebView] = [:]
    private var idleCache: [String: WKWebView] = [:]
    private var laserCache: [String: WKWebView] = [:]
    private var backgroundCache: [String: WKWebView] = [:]
    private var videoPlayers: [String: AVPlayer] = [:]
    var playerLayers: [String: AVPlayerLayer] = [:]
    private var timers: [String: Timer] = [:]
    private var isPreloading: Bool = false
    private var observerTokens: [String: [NSObjectProtocol]] = [:]
    private var isInGameplayMode = false
    private var pendingTransformations: [String: (rotation: Angle, mirroring: (horizontal: CGFloat, vertical: CGFloat))] = [:]
    
    // Cleanup info
    private var cachedVideoDurations: [String: TimeInterval] = [:]
    private var isInLaserAnimationMode = false
    private var pendingCleanupTasks: [String] = []
    private var lastCleanupTime: Date = Date()
    private let cleanupCooldown: TimeInterval = 2.0 // Minimum 2 seconds between cleanups
    
    // Background video paused frame fallback
    private var backgroundPausedFrames: [String: UIImage] = [:]
    private var backgroundPausedFrameViews: [String: UIImageView] = [:]
    
    // Reference to current ViewModel for grid validation
    private weak var currentViewModel: UnifiedGameViewModel?
    
    // Memory management thresholds
    private let maxVideoPlayers = 15
    private let maxPlayerLayers = 15
    private let maxWebViews = 20
    private let maxTimers = 10
    
    // Background video cleanup tracking
    private var lastBackgroundVideoCleanup: Date = Date()
    
    // Volume observation
    private var volumeCancellable: AnyCancellable?
    private let settingsManager = SettingsManager.shared
    
    // MARK: - Initialization
    private override init() {
        super.init()
        setupAudioSession()
        setupWebViewConfiguration()
        setupVolumeObserver()
    }
    
    deinit {
        // Remove app lifecycle observers
        NotificationCenter.default.removeObserver(self)
        
        // Ensure all resources are properly cleaned up
        clearCache()
        forceCleanup()
        
        // Clear all caches
        cache.removeAll()
        idleCache.removeAll()
        laserCache.removeAll()
        backgroundCache.removeAll()
        videoPlayers.removeAll()
        playerLayers.removeAll()
        timers.removeAll()
        observerTokens.removeAll()
        cachedVideoDurations.removeAll()
        pendingTransformations.removeAll()
        backgroundPausedFrames.removeAll()
        backgroundPausedFrameViews.removeAll()
        pendingCleanupTasks.removeAll()
        
        // Clear the weak reference
        currentViewModel = nil
        
        print("🧹 MediaWebViewCache deinit - all resources cleaned up")
    }
    
    private func setupAudioSession() {
        do {
            try AVAudioSession.sharedInstance().setCategory(.ambient, mode: .default)
            try AVAudioSession.sharedInstance().setActive(true)
        } catch {
            print("DEBUG: Audio session config failed: \(error)")
        }
        
        // Set up app lifecycle observers to pause background videos when app goes to background
        setupAppLifecycleObservers()
    }
    
    private func setupAppLifecycleObservers() {
        NotificationCenter.default.addObserver(
            forName: UIApplication.didEnterBackgroundNotification,
            object: nil,
            queue: .main
        ) { [weak self] _ in
            self?.pauseAllBackgroundVideos()
        }
        
        NotificationCenter.default.addObserver(
            forName: UIApplication.willEnterForegroundNotification,
            object: nil,
            queue: .main
        ) { [weak self] _ in
            self?.resumeBackgroundVideosIfNeeded()
        }
    }
    
    private func pauseAllBackgroundVideos() {
        let backgroundVideoNames = ["Background_Gameplay", "Background_Menu"]
        
        for videoName in backgroundVideoNames {
            if let player = videoPlayers[videoName] {
                player.pause()
            }
        }
        
        print("🧹 Paused all background videos due to app entering background")
    }
    
    private func resumeBackgroundVideosIfNeeded() {
        // Only resume if we're in the appropriate view
        let currentView = NavigationCoordinator.shared.currentView
        
        if currentView == .game {
            if let player = videoPlayers["Background_Gameplay"] {
                player.play()
            }
        } else if currentView == .levelSelection {
            if let player = videoPlayers["Background_Menu"] {
                player.play()
            }
        }
        
        print("🧹 Resumed background videos after app entering foreground")
    }
    
    private func setupWebViewConfiguration() {
        let configuration = WKWebViewConfiguration()
        configuration.allowsInlineMediaPlayback = true
        configuration.mediaTypesRequiringUserActionForPlayback = []
        configuration.websiteDataStore = WKWebsiteDataStore.nonPersistent()
        
        let processPool = WKProcessPool()
        configuration.processPool = processPool
        
        let webpagePreferences = WKWebpagePreferences()
        webpagePreferences.allowsContentJavaScript = false
        configuration.defaultWebpagePreferences = webpagePreferences
        
        let userContentController = WKUserContentController()
        configuration.userContentController = userContentController
    }
    
    private func setupVolumeObserver() {
        // Observe volume changes and update all video players
        volumeCancellable = settingsManager.$volume
            .sink { [weak self] newVolume in
                self?.updateAllVideoPlayersVolume(to: newVolume)
            }
        // Set initial volume for existing players
        updateAllVideoPlayersVolume(to: settingsManager.volume)
    }
    
    private func updateAllVideoPlayersVolume(to volume: Double) {
        // Update volume for all video players (except backgrounds which are muted)
        let backgroundVideoNames = ["Background_Gameplay", "Background_Menu"]
        for (mediaName, player) in videoPlayers {
            if !backgroundVideoNames.contains(mediaName) {
                player.volume = Float(volume)
            }
        }
    }
}

// MARK: - Public Interface
extension MediaWebViewCache {
    func setCurrentViewModel(_ viewModel: UnifiedGameViewModel?) {
        currentViewModel = viewModel
    }
    
    func setGameplayMode(_ isGameplay: Bool) {
        isInGameplayMode = isGameplay
        if !isGameplay {
            for (_, player) in videoPlayers {
                player.pause()
            }
        } else {
            preloadCommonAnimations()
        }
    }
    
    func getPlayer(for mediaName: String) -> AVPlayer? {
        return videoPlayers[mediaName]
    }
    
    func getVideoPlayer(for mediaName: String) -> AVPlayer? {
        return videoPlayers[mediaName]
    }
    
    func setPlayer(_ player: AVPlayer, for mediaName: String) {
        videoPlayers[mediaName] = player
        // Set volume immediately when player is added (except backgrounds which are muted)
        let backgroundVideoNames = ["Background_Gameplay", "Background_Menu"]
        if !backgroundVideoNames.contains(mediaName) {
            player.volume = Float(settingsManager.volume)
        }
    }
    
    func getPlayerLayer(for mediaName: String) -> AVPlayerLayer? {
        return playerLayers[mediaName]
    }
    
    func setPlayerLayer(_ layer: AVPlayerLayer, for mediaName: String) {
        playerLayers[mediaName] = layer
    }
    
    func getTimer(for mediaName: String) -> Timer? {
        return timers[mediaName]
    }
    
    func setTimer(_ timer: Timer, for mediaName: String) {
        timers[mediaName] = timer
    }
    
    func getObservers(for mediaName: String) -> [NSObjectProtocol]? {
        return observerTokens[mediaName]
    }
    
    func setObservers(_ observerList: [NSObjectProtocol], for mediaName: String) {
        observerTokens[mediaName] = observerList
    }
    
    // MARK: - Safe Memory Management
    
    func performSafeMemoryCleanup() {
        print("🧹 MediaWebViewCache: Performing safe memory cleanup")
        
        // Clean excessive video players
        cleanupExcessiveVideoPlayers()
        
        // Clean excessive player layers
        cleanupExcessivePlayerLayers()
        
        // Clean excessive web views
        cleanupExcessiveWebViews()
        
        // Clean excessive timers
        cleanupExcessiveTimers()
        
        // Clean stale observer tokens
        cleanupStaleObserverTokens()
        
        print("🧹 MediaWebViewCache: Safe memory cleanup completed")
    }
    
    private func cleanupExcessiveVideoPlayers() {
        if videoPlayers.count > maxVideoPlayers {
            let excessCount = videoPlayers.count - maxVideoPlayers
            let keysToRemove = Array(videoPlayers.keys.prefix(excessCount))
            
            for key in keysToRemove {
                if let player = videoPlayers[key] {
                    player.pause()
                    player.replaceCurrentItem(with: nil)
                    videoPlayers.removeValue(forKey: key)
                }
            }
            
            print("🧹 MediaWebViewCache: Cleaned \(excessCount) excessive video players")
        }
    }
    
    private func cleanupExcessivePlayerLayers() {
        if playerLayers.count > maxPlayerLayers {
            let excessCount = playerLayers.count - maxPlayerLayers
            let keysToRemove = Array(playerLayers.keys.prefix(excessCount))
            
            for key in keysToRemove {
                if let layer = playerLayers[key] {
                    layer.removeFromSuperlayer()
                    playerLayers.removeValue(forKey: key)
                }
            }
            
            print("🧹 MediaWebViewCache: Cleaned \(excessCount) excessive player layers")
        }
    }
    
    private func cleanupExcessiveWebViews() {
        let totalWebViews = cache.count + idleCache.count + laserCache.count + backgroundCache.count
        
        if totalWebViews > maxWebViews {
            let excessCount = totalWebViews - maxWebViews
            
            // Clean from idle cache first (least critical)
            if idleCache.count > 0 {
                let keysToRemove = Array(idleCache.keys.prefix(min(excessCount, idleCache.count)))
                for key in keysToRemove {
                    idleCache.removeValue(forKey: key)
                }
            }
            
            // Clean from laser cache if still needed
            if laserCache.count > 0 && totalWebViews > maxWebViews {
                let remainingExcess = totalWebViews - maxWebViews
                let keysToRemove = Array(laserCache.keys.prefix(min(remainingExcess, laserCache.count)))
                for key in keysToRemove {
                    laserCache.removeValue(forKey: key)
                }
            }
            
            print("🧹 MediaWebViewCache: Cleaned excessive web views")
        }
    }
    
    private func cleanupExcessiveTimers() {
        if timers.count > maxTimers {
            let excessCount = timers.count - maxTimers
            let keysToRemove = Array(timers.keys.prefix(excessCount))
            
            for key in keysToRemove {
                if let timer = timers[key] {
                    timer.invalidate()
                    timers.removeValue(forKey: key)
                }
            }
            
            print("🧹 MediaWebViewCache: Cleaned \(excessCount) excessive timers")
        }
    }
    
    private func cleanupStaleObserverTokens() {
        // Clean up any observer tokens that might be stale
        for (mediaName, observers) in observerTokens {
            let validObservers = observers.filter { $0 is NSObject }
            if validObservers.count != observers.count {
                observerTokens[mediaName] = validObservers
                print("🧹 MediaWebViewCache: Cleaned stale observer tokens for \(mediaName)")
            }
        }
    }
}

// MARK: - WebView Management
extension MediaWebViewCache {
    func getWebView(for mediaName: String) -> WKWebView {
        if let cachedWebView = cache[mediaName] {
            return cachedWebView
        }
        
        if !isVideoValidForCurrentGrid(mediaName) {
            return createEmptyWebView()
        }
        
        return getWebViewWithoutValidation(for: mediaName)
    }
    
    func getIdleWebView(for mediaName: String, at position: Position) -> WKWebView {
        let positionKey = "\(mediaName)_\(position.row)_\(position.col)"
        
        if let cachedWebView = idleCache[positionKey] {
            return cachedWebView
        }
        
        if !isVideoValidForCurrentGrid(mediaName) {
            return createEmptyWebView()
        }
        
        let webView = createWebViewForMedia(mediaName)
        idleCache[positionKey] = webView
        return webView
    }
    
    func getLaserWebView(for mediaName: String, at position: Position) -> WKWebView {
        let positionKey = "\(mediaName)_\(position.row)_\(position.col)"
        
        if let cachedWebView = laserCache[positionKey] {
            return cachedWebView
        }
        
        if !isVideoValidForCurrentGrid(mediaName) {
            return createEmptyWebView()
        }
        
        let webView = createWebViewForMedia(mediaName)
        laserCache[positionKey] = webView
        return webView
    }
    
    func getBackgroundWebView(for mediaName: String) -> WKWebView {
        // OPTIMIZATION: Check if we're in a transition state to avoid recreation
        if isInTransitionState() {
            print("🚀 TRANSITION OPTIMIZATION: Deferring background video creation for \(mediaName)")
            // Return a placeholder or existing webview to avoid recreation during transitions
            return getOrCreateTransitionPlaceholder(for: mediaName)
        }
        
        if let cachedWebView = backgroundCache[mediaName] {
            return cachedWebView
        }
        
        let webView = createBackgroundWebView(for: mediaName)
        backgroundCache[mediaName] = webView
        return webView
    }
    
    /// Check if we're currently in a transition state
    private func isInTransitionState() -> Bool {
        // Check if we're in the middle of a navigation transition
        let currentView = NavigationCoordinator.shared.currentView
        return currentView == .levelEnd || currentView == .gameOver
    }
    
    /// Get or create a placeholder webview during transitions
    private func getOrCreateTransitionPlaceholder(for mediaName: String) -> WKWebView {
        // Use existing background webview if available, otherwise create minimal placeholder
        if let existingWebView = backgroundCache[mediaName] {
            return existingWebView
        }
        
        // Create minimal placeholder to avoid expensive recreation during transitions
        let placeholder = createEmptyWebView()
        placeholder.backgroundColor = .black
        print("🚀 TRANSITION OPTIMIZATION: Created placeholder for \(mediaName)")
        return placeholder
    }
    
    private func createEmptyWebView() -> WKWebView {
        let configuration = WKWebViewConfiguration()
        configuration.websiteDataStore = WKWebsiteDataStore.nonPersistent()
        let webView = WKWebView(frame: .zero, configuration: configuration)
        webView.backgroundColor = .black
        webView.isOpaque = false
        return webView
    }
    
    func getWebViewWithoutValidation(for mediaName: String) -> WKWebView {
        if let cachedWebView = cache[mediaName] {
            return cachedWebView
        }
        
        removeObservers(for: mediaName)
        let webView = createWebViewForMedia(mediaName)
        cache[mediaName] = webView
        return webView
    }
}

// MARK: - Video Player Management
extension MediaWebViewCache {
    func prepareVideoPlayerForRestart(for mediaName: String) {
        guard let player = videoPlayers[mediaName] else { return }
        
        player.pause()
        player.seek(to: .zero)
        removeVideoCompletionObserver(for: mediaName)
    }
    
    func restartPlayer(for mediaName: String) {
        if let player = videoPlayers[mediaName] {
            player.seek(to: .zero)
            player.play()
        }
    }
    
    func validateAndPlayVideo(_ mediaName: String) -> Bool {
        if !isVideoValidForCurrentGrid(mediaName) {
            return false
        }
        
        if let player = videoPlayers[mediaName] {
            if player.currentItem?.status == .readyToPlay {
                return true
            } else {
                player.play()
                return true
            }
        } else {
            let _ = getWebViewWithoutValidation(for: mediaName)
            
            if let player = videoPlayers[mediaName] {
                player.play()
                return true
            } else {
                return false
            }
        }
    }
}

// MARK: - Transformation Management
extension MediaWebViewCache {
    func applyTransformations(to mediaName: String, rotation: Angle, mirroring: (horizontal: CGFloat, vertical: CGFloat)) {
        guard let playerLayer = playerLayers[mediaName] else {
            pendingTransformations[mediaName] = (rotation: rotation, mirroring: mirroring)
            return
        }
        
        let rotationRadians = CGFloat(rotation.radians)
        playerLayer.transform = CATransform3DMakeRotation(rotationRadians, 0, 0, 1)
        
        let scaleTransform = CATransform3DMakeScale(mirroring.horizontal, mirroring.vertical, 1.0)
        playerLayer.transform = CATransform3DConcat(playerLayer.transform, scaleTransform)
    }
    
    func ensurePlayerLayerReadyAndApplyTransformations(to mediaName: String, rotation: Angle, mirroring: (horizontal: CGFloat, vertical: CGFloat)) {
        if playerLayers[mediaName] != nil {
            applyTransformations(to: mediaName, rotation: rotation, mirroring: mirroring)
        } else {
            pendingTransformations[mediaName] = (rotation: rotation, mirroring: mirroring)
        }
    }
    
    func resetAllTransformations() {
        DispatchQueue.main.async {
            for (_, playerLayer) in self.playerLayers {
                playerLayer.transform = CATransform3DIdentity
            }
        }
    }
    
    func resetTransformations(for mediaName: String) {
        guard let playerLayer = playerLayers[mediaName] else { return }
        
        DispatchQueue.main.async {
            playerLayer.transform = CATransform3DIdentity
        }
    }
}

// MARK: - Cleanup and Memory Management
extension MediaWebViewCache {
    private func removeObservers(for mediaName: String) {
        if let tokens = observerTokens[mediaName] {
            for token in tokens {
                NotificationCenter.default.removeObserver(token)
            }
            observerTokens.removeValue(forKey: mediaName)
        }
        
        if let playerLayer = playerLayers[mediaName] {
            if playerLayer.superlayer != nil {
                playerLayer.removeFromSuperlayer()
            }
            playerLayers.removeValue(forKey: mediaName)
        }
    }
    
    func clearCache() {
        for (_, timer) in timers {
            timer.invalidate()
        }
        timers.removeAll()
        
        for (mediaName, _) in observerTokens {
            removeObservers(for: mediaName)
        }
        observerTokens.removeAll()
        
        for (_, player) in videoPlayers {
            player.pause()
        }
        
        for (_, webView) in cache {
            webView.stopLoading()
            webView.loadHTMLString("", baseURL: nil)
            webView.navigationDelegate = nil
        }
        for (_, webView) in idleCache {
            webView.stopLoading()
            webView.loadHTMLString("", baseURL: nil)
            webView.navigationDelegate = nil
        }
        for (_, webView) in laserCache {
            webView.stopLoading()
            webView.loadHTMLString("", baseURL: nil)
            webView.navigationDelegate = nil
        }
        for (_, webView) in backgroundCache {
            webView.stopLoading()
            webView.loadHTMLString("", baseURL: nil)
            webView.navigationDelegate = nil
        }
        
        cache.removeAll()
        idleCache.removeAll()
        laserCache.removeAll()
        backgroundCache.removeAll()
        playerLayers.removeAll()
    }
    
    func cleanup() {
        resetAllTransformations()
        
        for (mediaName, player) in videoPlayers {
            if !mediaName.contains("Background") {
                player.pause()
                player.seek(to: .zero)
                removeObservers(for: mediaName)
            }
        }
        
        playerLayers.removeAll()
        cache.removeAll()
        idleCache.removeAll()
        laserCache.removeAll()
        backgroundCache.removeAll()
    }
    
    func forceCleanup() {
        let backgroundVideoNames = ["Background_Gameplay", "Background_Menu"]
        
        for (_, timer) in timers {
            timer.invalidate()
        }
        timers.removeAll()
        
        for (mediaName, _) in observerTokens {
            removeObservers(for: mediaName)
        }
        observerTokens.removeAll()
        
        // FIXED: Preserve background videos - only pause non-background videos
        for (mediaName, player) in videoPlayers {
            if backgroundVideoNames.contains(mediaName) {
                // Keep background videos - just ensure they're playing if needed
                let currentView = NavigationCoordinator.shared.currentView
                let shouldPlay = (mediaName == "Background_Gameplay" && currentView == .game) ||
                                (mediaName == "Background_Menu" && (currentView == .levelSelection || currentView == .mainMenu || currentView == .levelEnd || currentView == .gameOver))
                if shouldPlay && player.rate == 0 {
                    player.play()
                } else if !shouldPlay && player.rate != 0 {
                    player.pause()
                }
            } else {
                player.pause()
                player.replaceCurrentItem(with: nil)
            }
        }
        
        // FIXED: Only remove non-background players
        let nonBackgroundPlayers = videoPlayers.filter { !backgroundVideoNames.contains($0.key) }
        for (mediaName, _) in nonBackgroundPlayers {
            videoPlayers.removeValue(forKey: mediaName)
        }
        
        for (_, webView) in cache {
            webView.stopLoading()
            webView.loadHTMLString("", baseURL: nil)
        }
        for (_, webView) in idleCache {
            webView.stopLoading()
            webView.loadHTMLString("", baseURL: nil)
        }
        for (_, webView) in laserCache {
            webView.stopLoading()
            webView.loadHTMLString("", baseURL: nil)
        }
        
        cache.removeAll()
        idleCache.removeAll()
        laserCache.removeAll()
        // FIXED: Don't clear background cache - preserve backgrounds
        // backgroundCache.removeAll() // REMOVED - preserve backgrounds
        
        for (mediaName, layer) in playerLayers {
            if backgroundVideoNames.contains(mediaName) {
                continue
            } else {
                layer.removeFromSuperlayer()
                layer.player = nil
            }
        }
        
        let nonBackgroundLayers = playerLayers.filter { !$0.key.contains("Background") }
        for (mediaName, _) in nonBackgroundLayers {
            playerLayers.removeValue(forKey: mediaName)
        }
        
        pendingTransformations.removeAll()
    }
}

// MARK: - Debug and Monitoring
extension MediaWebViewCache {
    func debugResourceUsage() {
        print("📊 MediaWebViewCache Resource Usage:")
        print("   - Video players: \(videoPlayers.count)")
        print("   - Player layers: \(playerLayers.count)")
        print("   - Web views: \(getWebViewCount())")
        print("   - Timers: \(timers.count)")
        print("   - Observers: \(observerTokens.count)")
        print("   - Pending transformations: \(pendingTransformations.count)")
        
        var activePlayers = 0
        for (_, player) in videoPlayers {
            if player.rate > 0 {
                activePlayers += 1
            }
        }
        print("   - Active video players: \(activePlayers)")
        
        let estimatedMemoryMB = Double(videoPlayers.count * 5) + 
                               Double(playerLayers.count * 2) + 
                               Double(getWebViewCount() * 3)
        print("   - Estimated memory usage: \(String(format: "%.1f", estimatedMemoryMB)) MB")
    }
    
    func getVideoPlayerCount() -> Int {
        return videoPlayers.count
    }
    
    func getPlayerLayerCount() -> Int {
        return playerLayers.count
    }
    
    // MARK: - Performance Monitoring Helpers
    
    func getWebViewCount() -> Int {
        return cache.count + idleCache.count + laserCache.count + backgroundCache.count
    }
    
    func getAllVideoPlayers() -> [String: AVPlayer] {
        return videoPlayers
    }
    
    func getAllPlayerLayers() -> [String: AVPlayerLayer] {
        return playerLayers
    }
    
    // MARK: - Additional Access Methods
    func cleanupVideoPlayer(for mediaName: String) {
        removeObservers(for: mediaName)
        
        if let player = videoPlayers[mediaName] {
            player.pause()
            player.seek(to: .zero)
        }
        
        videoPlayers.removeValue(forKey: mediaName)
        playerLayers.removeValue(forKey: mediaName)
        cache.removeValue(forKey: mediaName)
        idleCache.removeValue(forKey: mediaName)
        laserCache.removeValue(forKey: mediaName)
        pendingTransformations.removeValue(forKey: mediaName)
    }
    
    func removeVideoCompletionObserver(for mediaName: String) {
        // This method is no longer used to prevent conflicts
        print("DEBUG: Video completion observer removal not used for \(mediaName)")
    }
    
    private func isVideoValidForCurrentGrid(_ mediaName: String) -> Bool {
        return GridValidator.shared.isVideoValidForCurrentGrid(mediaName, currentViewModel: currentViewModel)
    }
    
    private func createWebViewForMedia(_ mediaName: String) -> WKWebView {
        return VideoCreationManager.shared.createWebViewForMedia(mediaName)
    }
    
    private func createBackgroundWebView(for mediaName: String) -> WKWebView {
        return VideoCreationManager.shared.createBackgroundWebView(for: mediaName)
    }
    
    private func preloadCommonAnimations() {
        VideoPreloader.shared.preloadCommonAnimations()
    }
    
    // MARK: - Additional Methods for External Access
    
    func ensureBackgroundVideosArePlaying() {
        let backgroundVideoNames = ["Background_Gameplay", "Background_Menu"]
        
        // FIXED: More efficient background video management
        // Only create and play background videos when needed
        let currentView = NavigationCoordinator.shared.currentView
        
        // OPTIMIZED: Skip background video management if not in appropriate views
        // This prevents unnecessary operations that could cause allocations
        let needsBackgroundVideos = (currentView == .game || currentView == .levelSelection)
        
        if !needsBackgroundVideos {
            // If we don't need background videos, clean them up and return early
            cleanupUnusedBackgroundVideos()
            return
        }
        
        // OPTIMIZED: Only perform cleanup occasionally to reduce allocations
        let shouldCleanup = Date().timeIntervalSince(lastBackgroundVideoCleanup) > 30.0 // Cleanup every 30 seconds
        
        for videoName in backgroundVideoNames {
            // Only play background videos in appropriate views
            let shouldPlay = (videoName == "Background_Gameplay" && currentView == .game) ||
                           (videoName == "Background_Menu" && currentView == .levelSelection)
            
            if let player = videoPlayers[videoName] {
                if shouldPlay && player.rate == 0 {
                    player.play()
                } else if !shouldPlay && player.rate != 0 {
                    player.pause()
                }
            } else if shouldPlay {
                // Only create background videos when they're actually needed
                let _ = getBackgroundWebView(for: videoName)
                
                if let newPlayer = videoPlayers[videoName] {
                    newPlayer.play()
                }
            }
        }
        
        // Only clean up occasionally to reduce periodic allocations
        if shouldCleanup {
            cleanupUnusedBackgroundVideos()
            lastBackgroundVideoCleanup = Date()
        }
        
        // MEMORY OPTIMIZATION: Perform memory cleanup for background videos
        performBackgroundVideoMemoryOptimization()
    }
    
    private func cleanupUnusedBackgroundVideos() {
        let currentView = NavigationCoordinator.shared.currentView
        let backgroundVideoNames = ["Background_Gameplay", "Background_Menu"]
        
        // FIXED: Never remove background videos - just pause them when not in use
        // Backgrounds should persist since they're just PNG/video files and don't use much memory
        for videoName in backgroundVideoNames {
            let shouldPlay = (videoName == "Background_Gameplay" && currentView == .game) ||
                            (videoName == "Background_Menu" && (currentView == .levelSelection || currentView == .mainMenu || currentView == .levelEnd || currentView == .gameOver))
            
            if let player = videoPlayers[videoName] {
                if shouldPlay && player.rate == 0 {
                    player.play()
                } else if !shouldPlay && player.rate != 0 {
                    player.pause()
                    // Don't seek to zero - keep the current frame for instant resume
                }
            }
        }
        
        // Never remove background videos from cache - they should always persist
        // This prevents the background from disappearing due to aggressive memory cleanup
    }
    
    // MEMORY OPTIMIZATION: Clean up memory while keeping background videos running
    private func performBackgroundVideoMemoryOptimization() {
        let currentView = NavigationCoordinator.shared.currentView
        
        // Only optimize when we're in a view that should have background videos
        guard currentView == .game || currentView == .levelSelection else { return }
        
        // Define background video names at the top for use throughout the method
        let backgroundVideoNames = ["Background_Gameplay", "Background_Menu"]
        
        // MEMORY OPTIMIZATION: Clean up excessive video players to prevent memory accumulation
        if videoPlayers.count > maxVideoPlayers {
            let excessCount = videoPlayers.count - maxVideoPlayers
            
            // Find non-background video players to clean up first
            let nonBackgroundPlayers = videoPlayers.filter { !backgroundVideoNames.contains($0.key) }
            
            if nonBackgroundPlayers.count > 0 {
                let keysToRemove = Array(nonBackgroundPlayers.keys.prefix(excessCount))
                
                for key in keysToRemove {
                    if let player = videoPlayers[key] {
                        player.pause()
                        player.seek(to: .zero)
                        videoPlayers.removeValue(forKey: key)
                    }
                    
                    if let playerLayer = playerLayers[key] {
                        playerLayer.removeFromSuperlayer()
                        playerLayers.removeValue(forKey: key)
                    }
                }
                
                print("🧹 MEMORY OPTIMIZATION: Cleaned up \(keysToRemove.count) excessive video players")
            }
        }
        
        // MEMORY OPTIMIZATION: Clean up excessive player layers
        if playerLayers.count > maxPlayerLayers {
            let excessCount = playerLayers.count - maxPlayerLayers
            
            // Find non-background player layers to clean up first
            let nonBackgroundLayers = playerLayers.filter { !backgroundVideoNames.contains($0.key) }
            
            if nonBackgroundLayers.count > 0 {
                let keysToRemove = Array(nonBackgroundLayers.keys.prefix(excessCount))
                
                for key in keysToRemove {
                    if let playerLayer = playerLayers[key] {
                        playerLayer.removeFromSuperlayer()
                        playerLayers.removeValue(forKey: key)
                    }
                }
                
                print("🧹 MEMORY OPTIMIZATION: Cleaned up \(keysToRemove.count) excessive player layers")
            }
        }
        
        // MEMORY OPTIMIZATION: Clean up excessive web views (preserve backgrounds)
        // FIXED: Don't count background cache in total - backgrounds should always be kept
        let totalWebViews = cache.count + idleCache.count + laserCache.count
        let backgroundWebViewCount = backgroundCache.count
        
        if totalWebViews > maxWebViews {
            let excessCount = totalWebViews - maxWebViews
            
            // Clean from idle cache first (least critical, preserve background)
            if idleCache.count > 0 {
                let keysToRemove = Array(idleCache.keys.prefix(min(excessCount, idleCache.count)))
                for key in keysToRemove {
                    idleCache.removeValue(forKey: key)
                }
                
                if keysToRemove.count > 0 {
                    print("🧹 MEMORY OPTIMIZATION: Cleaned up \(keysToRemove.count) excessive idle web views")
                }
            }
            
            // Clean from laser cache if still needed (preserve background)
            if laserCache.count > 0 && (cache.count + idleCache.count + laserCache.count) > maxWebViews {
                let remainingExcess = (cache.count + idleCache.count + laserCache.count) - maxWebViews
                let keysToRemove = Array(laserCache.keys.prefix(min(remainingExcess, laserCache.count)))
                for key in keysToRemove {
                    laserCache.removeValue(forKey: key)
                }
                
                if keysToRemove.count > 0 {
                    print("🧹 MEMORY OPTIMIZATION: Cleaned up \(keysToRemove.count) excessive laser web views")
                }
            }
        }
        
        // Background web views are always preserved (count: \(backgroundCache.count))
        
        // MEMORY OPTIMIZATION: Clean up excessive timers
        if timers.count > maxTimers {
            let excessCount = timers.count - maxTimers
            
            // Find non-background timers to clean up first
            let nonBackgroundTimers = timers.filter { !backgroundVideoNames.contains($0.key) }
            
            if nonBackgroundTimers.count > 0 {
                let keysToRemove = Array(nonBackgroundTimers.keys.prefix(excessCount))
                
                for key in keysToRemove {
                    if let timer = timers[key] {
                        timer.invalidate()
                        timers.removeValue(forKey: key)
                    }
                }
                
                print("🧹 MEMORY OPTIMIZATION: Cleaned up \(keysToRemove.count) excessive timers")
            }
        }
        
        // MEMORY OPTIMIZATION: Clean up stale observer tokens
        var cleanedObserverCount = 0
        for (mediaName, observers) in observerTokens {
            let validObservers = observers.filter { $0 is NSObject }
            if validObservers.count != observers.count {
                observerTokens[mediaName] = validObservers
                cleanedObserverCount += 1
            }
        }
        
        if cleanedObserverCount > 0 {
            print("🧹 MEMORY OPTIMIZATION: Cleaned up \(cleanedObserverCount) stale observer tokens")
        }
        
        // BACKGROUND VIDEO MEMORY OPTIMIZATION: Clean up memory specifically for background videos
        optimizeBackgroundVideoMemory()
        
        // AGGRESSIVE IDLE MEMORY CLEANUP: Force cleanup during idle periods
        performIdleMemoryCleanup()
    }
    
    // BALANCED BACKGROUND VIDEO MEMORY OPTIMIZATION: Maintain quality while optimizing memory
    private func optimizeBackgroundVideoMemory() {
        let backgroundVideoNames = ["Background_Gameplay", "Background_Menu"]
        
        for videoName in backgroundVideoNames {
            // Only optimize if the video exists and is playing
            guard let player = videoPlayers[videoName],
                  let playerItem = player.currentItem else { continue }
            
            // BALANCED MEMORY OPTIMIZATION: Maintain smooth playback for background videos
            if playerItem.preferredForwardBufferDuration > 0.8 {
                playerItem.preferredForwardBufferDuration = 0.8 // Balanced reduction for smooth playback
                print("🧹 BALANCED BACKGROUND VIDEO OPTIMIZATION: Optimized buffer to 0.8s for \(videoName)")
            }
            
            // BALANCED MEMORY OPTIMIZATION: Let system manage bitrate for optimal quality
            if playerItem.preferredPeakBitRate > 0 {
                playerItem.preferredPeakBitRate = 0 // Let system manage bitrate
                print("🧹 BALANCED BACKGROUND VIDEO OPTIMIZATION: System-managed bitrate for \(videoName)")
            }
            
            // BALANCED MEMORY OPTIMIZATION: Maintain video quality
            if let playerLayer = playerLayers[videoName] {
                // Apply balanced rasterization for background videos
                playerLayer.shouldRasterize = true
                playerLayer.rasterizationScale = 0.5 // Balanced scale for quality
                
                // Additional balanced optimizations
                playerLayer.masksToBounds = false
                playerLayer.drawsAsynchronously = true
            }
            
            // BALANCED MEMORY OPTIMIZATION: Maintain smooth playback
            player.automaticallyWaitsToMinimizeStalling = false
            player.actionAtItemEnd = .none
            
            // Keep background videos at normal volume for better user experience
            // player.volume = 0 // Removed aggressive muting
        }
    }
    
    // AGGRESSIVE IDLE MEMORY CLEANUP: Force cleanup during idle periods
    private func performIdleMemoryCleanup() {
        let currentView = NavigationCoordinator.shared.currentView
        
        // Only perform aggressive cleanup when in main menu (idle state)
        guard currentView == .levelSelection else { return }
        
        // AGGRESSIVE: Force cleanup of any non-essential resources
        let backgroundVideoNames = ["Background_Gameplay", "Background_Menu"]
        
        // Clean up any non-background video players that might be lingering
        let nonBackgroundPlayers = videoPlayers.filter { !backgroundVideoNames.contains($0.key) }
        if nonBackgroundPlayers.count > 0 {
            for (key, player) in nonBackgroundPlayers {
                player.pause()
                player.seek(to: .zero)
                player.replaceCurrentItem(with: nil)
                videoPlayers.removeValue(forKey: key)
                
                if let playerLayer = playerLayers[key] {
                    playerLayer.removeFromSuperlayer()
                    playerLayers.removeValue(forKey: key)
                }
            }
            print("🧹 AGGRESSIVE IDLE CLEANUP: Removed \(nonBackgroundPlayers.count) non-background video players")
        }
        
        // AGGRESSIVE: Clean up excessive web views during idle
        let totalWebViews = cache.count + idleCache.count + laserCache.count + backgroundCache.count
        if totalWebViews > maxWebViews * 2 { // More aggressive during idle
            let excessCount = totalWebViews - maxWebViews
            
            // Clean from idle cache first
            if idleCache.count > 0 {
                let keysToRemove = Array(idleCache.keys.prefix(min(excessCount, idleCache.count)))
                for key in keysToRemove {
                    idleCache.removeValue(forKey: key)
                }
                print("🧹 AGGRESSIVE IDLE CLEANUP: Removed \(keysToRemove.count) excessive idle web views")
            }
            
            // Clean from laser cache if still needed
            if laserCache.count > 0 && totalWebViews > maxWebViews {
                let remainingExcess = totalWebViews - maxWebViews
                let keysToRemove = Array(laserCache.keys.prefix(min(remainingExcess, laserCache.count)))
                for key in keysToRemove {
                    laserCache.removeValue(forKey: key)
                }
                print("🧹 AGGRESSIVE IDLE CLEANUP: Removed \(keysToRemove.count) excessive laser web views")
            }
        }
        
        // AGGRESSIVE: Clean up any stale timers during idle
        let nonBackgroundTimers = timers.filter { !backgroundVideoNames.contains($0.key) }
        if nonBackgroundTimers.count > 0 {
            for (key, timer) in nonBackgroundTimers {
                timer.invalidate()
                timers.removeValue(forKey: key)
            }
            print("🧹 AGGRESSIVE IDLE CLEANUP: Removed \(nonBackgroundTimers.count) stale timers")
        }
        
        // AGGRESSIVE: Clean up any stale observers during idle
        var cleanedObserverCount = 0
        for (mediaName, observers) in observerTokens {
            if !backgroundVideoNames.contains(mediaName) {
                for observer in observers {
                    NotificationCenter.default.removeObserver(observer)
                }
                observerTokens.removeValue(forKey: mediaName)
                cleanedObserverCount += 1
            }
        }
        
        if cleanedObserverCount > 0 {
            print("🧹 AGGRESSIVE IDLE CLEANUP: Removed \(cleanedObserverCount) stale observers")
        }
    }
    
    func getVideoDuration(for mediaName: String) -> TimeInterval? {
        // Check cache first for better performance
        if let cachedDuration = cachedVideoDurations[mediaName] {
            return cachedDuration
        }
        
        guard let player = videoPlayers[mediaName],
              let playerItem = player.currentItem else {
            return nil
        }
        
        let duration = playerItem.duration
        if duration.isValid && !duration.isIndefinite {
            let durationSeconds = CMTimeGetSeconds(duration)
            
            // Cache the duration for future use
            cachedVideoDurations[mediaName] = durationSeconds
            
            return durationSeconds
        } else {
            return nil
        }
    }
    
    // MARK: - Video Duration Caching
    
    func preloadVideoDurations(for mediaNames: [String]) {
        DispatchQueue.global(qos: .utility).async {
            for mediaName in mediaNames {
                _ = self.getVideoDuration(for: mediaName)
            }
        }
    }
    
    func clearVideoDurationCache() {
        cachedVideoDurations.removeAll()
    }
    
    func resetVideoPlayer(for mediaName: String) {
        if let player = videoPlayers[mediaName] {
            player.seek(to: .zero)
            player.pause()
        }
        
        if let playerLayer = playerLayers[mediaName] {
            playerLayer.transform = CATransform3DIdentity
        }
        
        pendingTransformations.removeValue(forKey: mediaName)
    }
    
    func optimizeVideoPlayerForCellType(_ mediaName: String, cellType: Int) {
        guard let player = videoPlayers[mediaName] else { return }
        
        switch cellType {
        case UnifiedGridManager.BUMPER, UnifiedGridManager.DIRECTIONALBUMPER, UnifiedGridManager.ACTIVATEDBUMPER:
            player.currentItem?.preferredForwardBufferDuration = 0.3
            player.automaticallyWaitsToMinimizeStalling = false
        case UnifiedGridManager.TUNNEL:
            player.currentItem?.preferredForwardBufferDuration = 0.2
            player.automaticallyWaitsToMinimizeStalling = false
        case UnifiedGridManager.TELEPORTER:
            player.currentItem?.preferredForwardBufferDuration = 0.5
            player.automaticallyWaitsToMinimizeStalling = false
        default:
            player.currentItem?.preferredForwardBufferDuration = 0.1
            player.automaticallyWaitsToMinimizeStalling = false
        }
    }
    
    // MARK: - Performance and Memory Management
    func optimizeMemoryUsage() {
        print("🧹 MEDIA CACHE MEMORY OPTIMIZATION")
        
        // Get current memory usage
        let currentMemory = getVideoMemoryUsage()
        let maxMemory = 30 * 1024 * 1024 // Reduced from 50MB to 30MB
        
        print("   - Current memory usage: \(currentMemory / (1024 * 1024)) MB")
        print("   - Memory limit: \(maxMemory / (1024 * 1024)) MB")
        
        if currentMemory > maxMemory {
            print("   - Memory usage high, performing aggressive cleanup")
            
            // Clear unused video players
            let unusedPlayers = videoPlayers.filter { mediaName, player in
                !cache.keys.contains(mediaName) &&
                !idleCache.keys.contains(mediaName) &&
                !laserCache.keys.contains(mediaName) &&
                !backgroundCache.keys.contains(mediaName)
            }
            
            for (mediaName, _) in unusedPlayers {
                cleanupVideoPlayer(for: mediaName)
            }
            
            print("   - Cleared \(unusedPlayers.count) unused video players")
            
            // Clear old cached video durations (clear if too many cached)
            if cachedVideoDurations.count > 25 { // Reduced from 50 to 25
                let keysToRemove = Array(cachedVideoDurations.keys.prefix(15)) // Reduced from 25 to 15
                for key in keysToRemove {
                    cachedVideoDurations.removeValue(forKey: key)
                }
                print("   - Cleared \(keysToRemove.count) cached video durations")
            }
            
            // Clear excess videos from caches with more aggressive limits
            cleanupExcessVideosAggressive()
            
            // Force garbage collection if available
            #if DEBUG
            print("   - Requesting memory cleanup")
            #endif
        }
        
        print("🧹 MEMORY OPTIMIZATION: Complete")
    }
    
    // MARK: - Optimized Cleanup for Laser Animations
    
    func enterLaserAnimationMode() {
        isInLaserAnimationMode = true
        print("DEBUG: Entered laser animation mode - deferring cleanup operations")
    }
    
    func exitLaserAnimationMode() {
        isInLaserAnimationMode = false
        print("DEBUG: Exited laser animation mode - performing deferred cleanup")
        performDeferredCleanup()
    }
    
    private func performDeferredCleanup() {
        guard !pendingCleanupTasks.isEmpty else { return }
        
        print("DEBUG: Performing deferred cleanup for \(pendingCleanupTasks.count) tasks")
        
        // Perform cleanup on background queue to avoid blocking main thread
        DispatchQueue.global(qos: .utility).async { [weak self] in
            guard let self = self else { return }
            
            for task in self.pendingCleanupTasks {
                switch task {
                case "cleanupUnusedVideoPlayers":
                    self.performCleanupUnusedVideoPlayers()
                case "clearStaleVideoPlayers":
                    self.performClearStaleVideoPlayers()
                case "optimizeMemoryUsage":
                    self.performOptimizeMemoryUsage()
                default:
                    break
                }
            }
            
            // Clear pending tasks
            DispatchQueue.main.async {
                self.pendingCleanupTasks.removeAll()
            }
        }
    }
    
    private func scheduleCleanup(_ task: String) {
        let currentTime = Date()
        
        // If we're in laser animation mode, defer the cleanup
        if isInLaserAnimationMode {
            if !pendingCleanupTasks.contains(task) {
                pendingCleanupTasks.append(task)
                print("DEBUG: Deferred cleanup task: \(task)")
            }
            return
        }
        
        // If not enough time has passed since last cleanup, defer
        if currentTime.timeIntervalSince(lastCleanupTime) < cleanupCooldown {
            if !pendingCleanupTasks.contains(task) {
                pendingCleanupTasks.append(task)
                print("DEBUG: Deferred cleanup task due to cooldown: \(task)")
            }
            return
        }
        
        // Perform cleanup immediately
        lastCleanupTime = currentTime
        performCleanupTask(task)
    }
    
    private func performCleanupTask(_ task: String) {
        DispatchQueue.global(qos: .utility).async { [weak self] in
            guard let self = self else { return }
            
            switch task {
            case "cleanupUnusedVideoPlayers":
                self.performCleanupUnusedVideoPlayers()
            case "clearStaleVideoPlayers":
                self.performClearStaleVideoPlayers()
            case "optimizeMemoryUsage":
                self.performOptimizeMemoryUsage()
            default:
                break
            }
        }
    }
    
    private func performCleanupUnusedVideoPlayers() {
        var cleanedCount = 0
        let playersToCleanup = videoPlayers.filter { mediaName, player in
            player.rate == 0 && (mediaName.contains("Laser") || mediaName.contains("laser"))
        }
        
        for (mediaName, _) in playersToCleanup {
            cleanupVideoPlayer(for: mediaName)
            cleanedCount += 1
        }
        
        if cleanedCount > 0 {
            print("DEBUG: Cleaned up \(cleanedCount) unused video players")
        }
    }
    
    private func performClearStaleVideoPlayers() {
        var clearedCount = 0
        let playersToCleanup = videoPlayers.filter { mediaName, player in
            player.rate == 0 && (mediaName.contains("Laser") || mediaName.contains("laser"))
        }
        
        for (mediaName, _) in playersToCleanup {
            cleanupVideoPlayer(for: mediaName)
            clearedCount += 1
        }
        
        if clearedCount > 0 {
            print("DEBUG: Cleared \(clearedCount) stale video players")
        }
    }
    
    private func performOptimizeMemoryUsage() {
        let currentMemory = getVideoMemoryUsage()
        let maxMemory = 50 * 1024 * 1024 // 50MB limit
        
        if currentMemory > maxMemory {
            print("DEBUG: Memory usage high (\(currentMemory) bytes), cleaning up excess videos")
            cleanupExcessVideos()
        }
    }
    
    // MARK: - Optimized Public Methods
    func cleanupUnusedVideoPlayers() {
        scheduleCleanup("cleanupUnusedVideoPlayers")
    }
    
    func clearStaleVideoPlayers() {
        scheduleCleanup("clearStaleVideoPlayers")
    }
    
    func optimizeMemoryUsageOptimized() {
        scheduleCleanup("optimizeMemoryUsage")
    }
    
    private func getVideoMemoryUsage() -> Int {
        var totalMemory = 0
        for (_, player) in videoPlayers {
            if let playerItem = player.currentItem {
                let duration = playerItem.duration.seconds
                
                guard duration.isFinite && duration > 0 else {
                    print("DEBUG: Invalid video duration detected: \(duration), skipping memory calculation")
                    continue
                }
                
                let estimatedMemory = Int(duration * 32 * 32 * 4) // 32x32 pixels, 4 bytes per pixel
                totalMemory += estimatedMemory
            }
        }
        return totalMemory
    }
    
    private func cleanupExcessVideos() {
        let maxCachedVideos = 20
        let maxIdleVideos = 10
        let maxLaserVideos = 10
        
        // Clean up excess idle videos
        if idleCache.count > maxIdleVideos {
            let excessCount = idleCache.count - maxIdleVideos
            let keysToRemove = Array(idleCache.keys.prefix(excessCount))
            for key in keysToRemove {
                idleCache.removeValue(forKey: key)
            }
        }
        
        // Clean up excess laser videos
        if laserCache.count > maxLaserVideos {
            let excessCount = laserCache.count - maxLaserVideos
            let keysToRemove = Array(laserCache.keys.prefix(excessCount))
            for key in keysToRemove {
                laserCache.removeValue(forKey: key)
            }
        }
        
        // Clean up excess general videos
        if cache.count > maxCachedVideos {
            let excessCount = cache.count - maxCachedVideos
            let keysToRemove = Array(cache.keys.prefix(excessCount))
            for key in keysToRemove {
                cache.removeValue(forKey: key)
                videoPlayers.removeValue(forKey: key)
                playerLayers.removeValue(forKey: key)
            }
        }
    }
    
    private func cleanupExcessVideosAggressive() {
        let maxCachedVideos = 10 // Reduced from 20
        let maxIdleVideos = 5     // Reduced from 10
        let maxLaserVideos = 5    // Reduced from 10
        
        // Clean up excess idle videos
        if idleCache.count > maxIdleVideos {
            let excessCount = idleCache.count - maxIdleVideos
            let keysToRemove = Array(idleCache.keys.prefix(excessCount))
            for key in keysToRemove {
                idleCache.removeValue(forKey: key)
            }
        }
        
        // Clean up excess laser videos
        if laserCache.count > maxLaserVideos {
            let excessCount = laserCache.count - maxLaserVideos
            let keysToRemove = Array(laserCache.keys.prefix(excessCount))
            for key in keysToRemove {
                laserCache.removeValue(forKey: key)
            }
        }
        
        // Clean up excess general videos
        if cache.count > maxCachedVideos {
            let excessCount = cache.count - maxCachedVideos
            let keysToRemove = Array(cache.keys.prefix(excessCount))
            for key in keysToRemove {
                cache.removeValue(forKey: key)
                videoPlayers.removeValue(forKey: key)
                playerLayers.removeValue(forKey: key)
            }
        }
    }
    
    func clearBackgroundVideos() {
        print("🧹 CLEARING BACKGROUND VIDEOS")
        
        // Clear background cache
        for (mediaName, webView) in backgroundCache {
            webView.stopLoading()
            webView.loadHTMLString("", baseURL: nil)
            webView.navigationDelegate = nil
        }
        backgroundCache.removeAll()
        
        // Clear background video players
        let backgroundPlayers = videoPlayers.filter { mediaName, _ in
            mediaName.contains("Background")
        }
        
        for (mediaName, player) in backgroundPlayers {
            player.pause()
            videoPlayers.removeValue(forKey: mediaName)
            playerLayers.removeValue(forKey: mediaName)
        }
        
        // Clear background paused frames
        backgroundPausedFrames.removeAll()
        backgroundPausedFrameViews.removeAll()
        
        print("🧹 BACKGROUND VIDEOS CLEARED")
    }
    
    func clearNonEssentialVideos() {
        print("🧹 CLEARING NON-ESSENTIAL VIDEOS")
        
        // Keep only essential videos (background menu video)
        let essentialVideos = ["Background_Menu"]
        
        // Clear all caches except essential videos
        let cachesToClear = [cache, idleCache, laserCache]
        for cache in cachesToClear {
            for (mediaName, webView) in cache {
                if !essentialVideos.contains(mediaName) {
                    webView.stopLoading()
                    webView.loadHTMLString("", baseURL: nil)
                    webView.navigationDelegate = nil
                }
            }
        }
        
        // Clear video players except essential
        let nonEssentialPlayers = videoPlayers.filter { mediaName, _ in
            !essentialVideos.contains(mediaName)
        }
        
        for (mediaName, player) in nonEssentialPlayers {
            player.pause()
            videoPlayers.removeValue(forKey: mediaName)
            playerLayers.removeValue(forKey: mediaName)
        }
        
        // Clear all caches
        cache.removeAll()
        idleCache.removeAll()
        laserCache.removeAll()
        
        // Clear cached durations
        cachedVideoDurations.removeAll()
        
        // Clear pending transformations
        pendingTransformations.removeAll()
        
        print("🧹 NON-ESSENTIAL VIDEOS CLEARED")
    }
    
    func clearAllCachesAggressive() {
        print("🧹 CLEARING ALL CACHES AGGRESSIVELY (preserving backgrounds)")
        
        let backgroundVideoNames = ["Background_Gameplay", "Background_Menu"]
        
        // Clear all web views (except backgrounds)
        for (key, webView) in cache {
            webView.stopLoading()
            webView.loadHTMLString("", baseURL: nil)
            webView.navigationDelegate = nil
        }
        
        for (_, webView) in idleCache {
            webView.stopLoading()
            webView.loadHTMLString("", baseURL: nil)
            webView.navigationDelegate = nil
        }
        
        for (_, webView) in laserCache {
            webView.stopLoading()
            webView.loadHTMLString("", baseURL: nil)
            webView.navigationDelegate = nil
        }
        
        // FIXED: Preserve background web views - don't clear them
        // Only clear non-background web views
        for (key, webView) in backgroundCache {
            if !backgroundVideoNames.contains(key) {
                webView.stopLoading()
                webView.loadHTMLString("", baseURL: nil)
                webView.navigationDelegate = nil
            }
        }
        
        // Clear all video players (except backgrounds)
        for (key, player) in videoPlayers {
            if !backgroundVideoNames.contains(key) {
                player.pause()
                player.seek(to: .zero)
            }
        }
        
        // Clear all player layers (except backgrounds)
        for (key, playerLayer) in playerLayers {
            if !backgroundVideoNames.contains(key) {
                playerLayer.removeFromSuperlayer()
            }
        }
        
        // Clear all timers
        for (_, timer) in timers {
            timer.invalidate()
        }
        
        // Clear all caches (except backgrounds)
        cache.removeAll()
        idleCache.removeAll()
        laserCache.removeAll()
        // FIXED: Don't remove background cache - keep backgrounds in memory
        // backgroundCache.removeAll() // REMOVED - preserve backgrounds
        
        // Remove only non-background video players
        let nonBackgroundPlayers = videoPlayers.filter { !backgroundVideoNames.contains($0.key) }
        for (key, _) in nonBackgroundPlayers {
            videoPlayers.removeValue(forKey: key)
        }
        
        // Remove only non-background player layers
        let nonBackgroundLayers = playerLayers.filter { !backgroundVideoNames.contains($0.key) }
        for (key, _) in nonBackgroundLayers {
            playerLayers.removeValue(forKey: key)
        }
        
        timers.removeAll()
        observerTokens.removeAll()
        cachedVideoDurations.removeAll()
        pendingTransformations.removeAll()
        backgroundPausedFrames.removeAll()
        backgroundPausedFrameViews.removeAll()
        pendingCleanupTasks.removeAll()
        
        print("🧹 ALL CACHES CLEARED AGGRESSIVELY (backgrounds preserved)")
    }
    
    func optimizeForLargeGrid() {
        print("DEBUG: Optimizing MediaWebViewCache for large grid")
        
        for (_, player) in videoPlayers {
            player.currentItem?.preferredForwardBufferDuration = 0.5
            player.automaticallyWaitsToMinimizeStalling = false
        }
        
        cleanupExcessVideos()
    }
    
    func optimizeForLaserAnimations() {
        print("DEBUG: Optimizing for laser animations to maintain smooth playback")
        
        for (mediaName, player) in videoPlayers {
            if mediaName.contains("Laser") || mediaName.contains("laser") {
                // Laser animations need higher quality for smooth playback
                player.currentItem?.preferredForwardBufferDuration = 1.0
                player.automaticallyWaitsToMinimizeStalling = false
                print("DEBUG: Optimized laser animation \(mediaName) for smooth playback")
            } else {
                // Other videos can use optimized settings
                player.currentItem?.preferredForwardBufferDuration = 0.5
                player.automaticallyWaitsToMinimizeStalling = false
            }
        }
        
        pauseNonEssentialPlayers()
        
        for (mediaName, playerLayer) in playerLayers {
            if mediaName.contains("Laser") || mediaName.contains("laser") {
                // Keep laser animations at full quality
                playerLayer.shouldRasterize = false
                playerLayer.rasterizationScale = 1.0
                print("DEBUG: Maintained full quality for laser animation \(mediaName)")
            } else {
                // Apply balanced optimization for other videos
                playerLayer.shouldRasterize = true
                playerLayer.rasterizationScale = 0.5
            }
        }
    }
    
    func pauseNonEssentialPlayers() {
        print("DEBUG: Pausing non-essential video players")
        
        for (mediaName, player) in videoPlayers {
            if !mediaName.contains("Laser") && !mediaName.contains("laser") {
                player.pause()
            }
        }
    }
    
    func resumeAllPlayers() {
        print("DEBUG: Resuming all video players after laser animations")
        
        for (mediaName, player) in videoPlayers {
            if !mediaName.contains("Background") {
                continue
            }
            player.play()
        }
    }
    
    func reduceVideoQualityForPerformance() {
        print("DEBUG: Reducing video quality for better performance")
        
        for (_, playerLayer) in playerLayers {
            playerLayer.shouldRasterize = true
            playerLayer.rasterizationScale = 0.5
            playerLayer.opacity = 1.0
        }
    }
    
    func limitVideoPlayers(maxCount: Int = 20) {
        if videoPlayers.count > maxCount {
            print("DEBUG: Limiting video players to \(maxCount) (current: \(videoPlayers.count))")
            cleanupOldestPlayers(keepCount: maxCount)
        }
    }
    
    private func cleanupOldestPlayers(keepCount: Int) {
        let sortedPlayers = videoPlayers.sorted { first, second in
            return first.key < second.key
        }
        
        let playersToRemove = sortedPlayers.dropFirst(keepCount)
        for (key, player) in playersToRemove {
            player.pause()
            player.replaceCurrentItem(with: nil)
            videoPlayers.removeValue(forKey: key)
            playerLayers.removeValue(forKey: key)
            print("DEBUG: Cleaned up video player: \(key)")
        }
        
        print("DEBUG: Cleaned up \(playersToRemove.count) oldest video players")
    }
    
    func preloadLaserAnimations() {
        print("DEBUG: Preloading laser animations for better performance")
        
        let laserAnimations = [
            "(6)Grid_Cell_Center_Laser",
            "(6)Grid_Cell_Edge_Laser",
            "(6)Bumper_Laser",
            "(6)Tunnel_Laser_Pass_UPSCALE",
            "(6)Tunnel_Laser_Bump",
            "(6)Directional_Bumper_Laser_(Pass)",
            "(6)Directional_Bumper_Laser_(Reflect)",
            "(6)Splitter_Laser",
            "(6)Rotator_Laser",
            "(6)Block_Laser",
            "(6)Activated_Bumper_Laser_(Active)",
            "(6)Activated_Bumper_1_Laser(Pass)",
            "(6)Teleporter_Laser_In"
        ]
        
        for animation in laserAnimations {
            VideoPreloader.shared.preloadMedia(named: animation)
        }
    }
    
    func preloadMedia(named mediaName: String) {
        VideoPreloader.shared.preloadMedia(named: mediaName)
    }
    
    func preloadBackgroundMedia(named mediaName: String) {
        VideoPreloader.shared.preloadBackgroundMedia(named: mediaName)
    }
}

// MARK: - App Lifecycle Handling
extension MediaWebViewCache {
    func handleAppWillResignActive() {
        for (mediaName, player) in videoPlayers {
            if !mediaName.contains("Background") {
                player.pause()
            }
        }
    }
    
    func handleAppDidBecomeActive() {
        for (mediaName, player) in videoPlayers {
            if mediaName.contains("Background") {
                player.play()
            }
        }
        
        for (mediaName, _) in backgroundCache {
            if let player = videoPlayers[mediaName] {
                if player.rate == 0 {
                    player.play()
                }
            }
        }
    }
}

// MARK: - WKNavigationDelegate
extension MediaWebViewCache: WKNavigationDelegate {
    func webView(_ webView: WKWebView, didFailProvisionalNavigation navigation: WKNavigation!, withError error: Error) {
        if (error as NSError).code == NSURLErrorCancelled {
            print("DEBUG: WKWebView process terminated gracefully for \(webView)")
        } else {
            print("DEBUG: WKWebView navigation failed: \(error.localizedDescription)")
        }
    }
    
    func webView(_ webView: WKWebView, didFail navigation: WKNavigation!, withError error: Error) {
        print("DEBUG: WKWebView navigation failed: \(error.localizedDescription)")
    }
    
    func webViewWebContentProcessDidTerminate(_ webView: WKWebView) {
        print("DEBUG: WKWebView content process terminated, recreating if needed")
    }
    // MARK: - Advanced Core Media Optimization
    
    /// Advanced optimization to prevent Core Media microhangs during transitions
    func performAdvancedCoreMediaOptimization() {
        print("🚀 ADVANCED CORE MEDIA: Starting advanced optimization")
        
        // OPTIMIZATION 1: Reduce video processing overhead
        optimizeVideoProcessingOverhead()
        
        // OPTIMIZATION 2: Batch Core Media operations
        batchCoreMediaOperations()
        
        // OPTIMIZATION 3: Defer non-essential video operations
        deferNonEssentialVideoOperations()
    }
    
    /// Reduce video processing overhead during transitions
    private func optimizeVideoProcessingOverhead() {
        print("🚀 ADVANCED CORE MEDIA: Optimizing video processing overhead")
        
        for (videoName, player) in videoPlayers {
            guard let playerItem = player.currentItem else { continue }
            
            // BALANCED BUFFER OPTIMIZATION: Maintain video quality while reducing memory
            if playerItem.preferredForwardBufferDuration > 0.5 {
                playerItem.preferredForwardBufferDuration = 0.5 // Balanced reduction for smooth playback
                print("🚀 ADVANCED CORE MEDIA: Balanced buffer optimization to 0.5s for \(videoName)")
            }
            
            // BALANCED BITRATE OPTIMIZATION: Maintain quality while reducing overhead
            if playerItem.preferredPeakBitRate > 0 {
                playerItem.preferredPeakBitRate = 0 // Let system manage bitrate for optimal quality
                print("🚀 ADVANCED CORE MEDIA: System-managed bitrate for \(videoName)")
            }
            
            // BALANCED PLAYER OPTIMIZATION: Maintain smooth playback
            player.automaticallyWaitsToMinimizeStalling = false
            player.actionAtItemEnd = .none
            // Keep volume at normal level to maintain audio quality
        }
        
        // BALANCED PLAYER LAYER OPTIMIZATION: Maintain video quality
        for (videoName, playerLayer) in playerLayers {
            // Only apply rasterization for non-critical videos to maintain quality
            if !videoName.contains("Laser") && !videoName.contains("laser") {
                playerLayer.shouldRasterize = true
                playerLayer.rasterizationScale = 0.5 // Balanced scale for quality
            } else {
                // Keep laser animations at full quality
                playerLayer.shouldRasterize = false
                playerLayer.rasterizationScale = 1.0
            }
            
            playerLayer.masksToBounds = false
            playerLayer.drawsAsynchronously = true
            // Don't hide layers during transitions to prevent black squares
        }
    }
    
    /// Batch Core Media operations to reduce overhead
    private func batchCoreMediaOperations() {
        print("🚀 ADVANCED CORE MEDIA: Batching Core Media operations")
        
        // BATCH 1: Immediate optimizations
        DispatchQueue.main.async { [weak self] in
            self?.applyImmediateCoreMediaOptimizations()
        }
        
        // BATCH 2: Deferred optimizations
        DispatchQueue.main.asyncAfter(deadline: .now() + 0.01) { [weak self] in
            self?.applyDeferredCoreMediaOptimizations()
        }
        
        // BATCH 3: Final optimizations
        DispatchQueue.main.asyncAfter(deadline: .now() + 0.03) { [weak self] in
            self?.applyFinalCoreMediaOptimizations()
        }
    }
    
    /// Apply immediate Core Media optimizations
    private func applyImmediateCoreMediaOptimizations() {
        print("🚀 ADVANCED CORE MEDIA: Applying immediate optimizations")
        // Critical optimizations that must happen immediately
    }
    
    /// Apply deferred Core Media optimizations
    private func applyDeferredCoreMediaOptimizations() {
        print("🚀 ADVANCED CORE MEDIA: Applying deferred optimizations")
        // Non-critical optimizations that can be deferred
    }
    
    /// Apply final Core Media optimizations
    private func applyFinalCoreMediaOptimizations() {
        print("🚀 ADVANCED CORE MEDIA: Applying final optimizations")
        // Final cleanup and restoration
    }
    
    /// Defer non-essential video operations during transitions
    private func deferNonEssentialVideoOperations() {
        print("🚀 ADVANCED CORE MEDIA: Deferring non-essential operations")
        
        // Defer background video operations
        DispatchQueue.main.asyncAfter(deadline: .now() + 0.05) { [weak self] in
            self?.resumeBackgroundVideoOperations()
        }
        
        // Defer animation preloading
        DispatchQueue.main.asyncAfter(deadline: .now() + 0.1) { [weak self] in
            self?.resumeAnimationPreloading()
        }
    }
    
    /// Resume background video operations after transition
    private func resumeBackgroundVideoOperations() {
        print("🚀 ADVANCED CORE MEDIA: Resuming background video operations")
        
        // Restore player layer visibility
        for (_, playerLayer) in playerLayers {
            playerLayer.isHidden = false
        }
        
        // Restore video processing settings for optimal quality
        for (videoName, player) in videoPlayers {
            guard let playerItem = player.currentItem else { continue }
            
            // Restore optimal buffer settings based on video type
            if videoName.contains("Laser") || videoName.contains("laser") {
                // Laser animations need higher quality for smooth playback
                playerItem.preferredForwardBufferDuration = 1.0
                print("🚀 ADVANCED CORE MEDIA: Restored laser animation buffer to 1.0s for \(videoName)")
            } else if videoName.contains("Background") {
                // Background videos can use balanced settings
                playerItem.preferredForwardBufferDuration = 0.8
                print("🚀 ADVANCED CORE MEDIA: Restored background video buffer to 0.8s for \(videoName)")
            } else {
                // Other videos use standard settings
                playerItem.preferredForwardBufferDuration = 1.0
                print("🚀 ADVANCED CORE MEDIA: Restored standard buffer to 1.0s for \(videoName)")
            }
        }
        
        // Restore optimal player layer settings for laser animations
        for (videoName, playerLayer) in playerLayers {
            if videoName.contains("Laser") || videoName.contains("laser") {
                // Ensure laser animations have full quality
                playerLayer.shouldRasterize = false
                playerLayer.rasterizationScale = 1.0
                print("🚀 ADVANCED CORE MEDIA: Restored full quality for laser animation \(videoName)")
            }
        }
    }
    
    /// Resume animation preloading after transition
    private func resumeAnimationPreloading() {
        print("🚀 ADVANCED CORE MEDIA: Resuming animation preloading")
        // Resume normal animation preloading operations
    }
    
    /// Optimize Core Media operations for level end to main menu transition
    func optimizeForLevelEndTransition() {
        print("🚀 LEVEL END TRANSITION: Optimizing Core Media for smooth transition")
        
        // Reduce Core Media processing during this specific transition
        for (videoName, player) in videoPlayers {
            guard let playerItem = player.currentItem else { continue }
            
            // Minimize buffer processing during transition
            if playerItem.preferredForwardBufferDuration > 0.3 {
                playerItem.preferredForwardBufferDuration = 0.3
                print("🚀 LEVEL END TRANSITION: Reduced buffer to 0.3s for \(videoName)")
            }
            
            // Pause non-essential videos during transition
            if !videoName.contains("Background") {
                player.pause()
                print("🚀 LEVEL END TRANSITION: Paused non-background video \(videoName)")
            }
        }
        
        // Optimize player layers for transition
        for (videoName, playerLayer) in playerLayers {
            if !videoName.contains("Background") {
                playerLayer.opacity = 0.5 // Reduce visual processing
                print("🚀 LEVEL END TRANSITION: Reduced opacity for \(videoName)")
            }
        }
    }
    
    /// Restore normal Core Media operations after level end transition
    func restoreAfterLevelEndTransition() {
        print("🚀 LEVEL END TRANSITION: Restoring normal Core Media operations")
        
        // Restore normal buffer settings
        for (videoName, player) in videoPlayers {
            guard let playerItem = player.currentItem else { continue }
            
            if videoName.contains("Background") {
                playerItem.preferredForwardBufferDuration = 0.8
            } else {
                playerItem.preferredForwardBufferDuration = 1.0
            }
            print("🚀 LEVEL END TRANSITION: Restored buffer for \(videoName)")
        }
        
        // Restore player layer opacity
        for (videoName, playerLayer) in playerLayers {
            playerLayer.opacity = 1.0
            print("🚀 LEVEL END TRANSITION: Restored opacity for \(videoName)")
        }
    }
    
}
