import Foundation
import AVKit

// MARK: - Video Preloader
class VideoPreloader {
    static let shared = VideoPreloader()
    
    private var preloadedVideos: Set<String> = []
    private var preloadQueue: [String] = []
    private var isPreloading: Bool = false
    
    private init() {}
    
    // MARK: - Smart Preloading Strategy
    func smartPreloadForGrid(_ gridManager: UnifiedGridManager) {
        preloadedVideos.removeAll()
        preloadQueue.removeAll()
        
        let settingsManager = SettingsManager.shared
        
        if settingsManager.laserOnlyMode {
            preloadLaserOnlyMode(gridManager)
        } else {
            preloadFullMode(gridManager)
        }
        
        preloadNextVideo()
    }
    
    private func preloadLaserOnlyMode(_ gridManager: UnifiedGridManager) {
        var neededVideos: Set<String> = []
        
        for row in 0..<gridManager.grid.count {
            for col in 0..<gridManager.grid[row].count {
                let cell = gridManager.grid[row][col]
                
                if let laserVideo = VideoNameMapper.shared.getLaserVideoName(for: cell) {
                    neededVideos.insert(laserVideo)
                }
                
                if cell.type == UnifiedGridManager.DIRECTIONALBUMPER {
                    neededVideos.insert("(6)Directional_Bumper_Laser_(Pass)")
                    neededVideos.insert("(6)Directional_Bumper_Laser_(Reflect)")
                }
                
                if cell.type == UnifiedGridManager.TUNNEL {
                    neededVideos.insert("(6)Tunnel_Laser_Pass_UPSCALE")
                    neededVideos.insert("(6)Tunnel_Laser_Bump")
                }
            }
        }
        
        for video in neededVideos {
            preloadQueue.append(video)
        }
    }
    
    private func preloadFullMode(_ gridManager: UnifiedGridManager) {
        var neededVideos: Set<String> = []
        
        for row in 0..<gridManager.grid.count {
            for col in 0..<gridManager.grid[row].count {
                let cell = gridManager.grid[row][col]
                
                if let idleVideo = VideoNameMapper.shared.getIdleVideoName(for: cell) {
                    neededVideos.insert(idleVideo)
                }
                
                if let laserVideo = VideoNameMapper.shared.getLaserVideoName(for: cell) {
                    neededVideos.insert(laserVideo)
                }
                
                if cell.type == UnifiedGridManager.DIRECTIONALBUMPER {
                    neededVideos.insert("(6)Directional_Bumper_Laser_(Pass)")
                    neededVideos.insert("(6)Directional_Bumper_Laser_(Reflect)")
                }
                
                if cell.type == UnifiedGridManager.TUNNEL {
                    neededVideos.insert("(6)Tunnel_Laser_Pass_UPSCALE")
                    neededVideos.insert("(6)Tunnel_Laser_Bump")
                }
            }
        }
        
        let idleVideos = neededVideos.filter { $0.contains("Idle") }
        let laserVideos = neededVideos.filter { $0.contains("Laser") }
        
        for video in idleVideos {
            preloadQueue.append(video)
        }
        
        for video in laserVideos {
            preloadQueue.append(video)
        }
    }
    
    private func preloadNextVideo() {
        guard !isPreloading && !preloadQueue.isEmpty else { return }
        
        isPreloading = true
        let videoName = preloadQueue.removeFirst()
        
        let _ = MediaWebViewCache.shared.getWebViewWithoutValidation(for: videoName)
        
        if let player = MediaWebViewCache.shared.getVideoPlayer(for: videoName) {
            if let playerItem = player.currentItem {
                if playerItem.status == .readyToPlay {
                    preloadedVideos.insert(videoName)
                    isPreloading = false
                    preloadNextVideo()
                    return
                }
                
                player.play()
                
                DispatchQueue.main.asyncAfter(deadline: .now() + 0.1) { [weak self] in
                    player.pause()
                    player.seek(to: .zero)
                    self?.preloadedVideos.insert(videoName)
                    self?.isPreloading = false
                    self?.preloadNextVideo()
                }
            }
        } else {
            isPreloading = false
            preloadNextVideo()
        }
    }
    
    // MARK: - Legacy Preloading
    func preloadMedia(named mediaName: String) {
        guard !isPreloading else { return }
        isPreloading = true
        
        let _ = MediaWebViewCache.shared.getWebViewWithoutValidation(for: mediaName)
        
        if let player = MediaWebViewCache.shared.getVideoPlayer(for: mediaName) {
            if let playerItem = player.currentItem {
                if playerItem.status == .readyToPlay {
                    isPreloading = false
                    return
                }
                
                player.play()
                
                DispatchQueue.main.asyncAfter(deadline: .now() + 0.1) { [weak self] in
                    player.pause()
                    player.seek(to: .zero)
                    self?.isPreloading = false
                }
            }
        } else {
            isPreloading = false
        }
    }
    
    func preloadBackgroundMedia(named mediaName: String) {
        guard !isPreloading else { return }
        isPreloading = true
        
        let _ = MediaWebViewCache.shared.getBackgroundWebView(for: mediaName)
        
        if let player = MediaWebViewCache.shared.getVideoPlayer(for: mediaName) {
            if let playerItem = player.currentItem {
                if playerItem.status == .readyToPlay {
                    isPreloading = false
                    return
                }
                
                player.play()
                
                DispatchQueue.main.asyncAfter(deadline: .now() + 1.0) { [weak self] in
                    self?.isPreloading = false
                }
            }
        } else {
            isPreloading = false
        }
    }
    
    // MARK: - Common Animations Preloading
    func preloadCommonAnimations() {
        let commonAnimations = [
            "(6)Grid_Cell_Center_Laser",
            "(6)Grid_Cell_Edge_Laser", 
            "(6)Bumper_Laser",
            "(6)Tunnel_Laser_Pass_UPSCALE",
            "(6)Tunnel_Laser_Bump",
            "(6)Directional_Bumper_Laser_(Pass)",
            "(6)Directional_Bumper_Laser_(Reflect)",
            "Bumper_Idle",
            "Tunnel_Idle",
            "Directional_Bumper_Idle"
        ]
        
        for animation in commonAnimations {
            preloadMedia(named: animation)
        }
    }
    
    func preloadLaserAnimations() {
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
            preloadMedia(named: animation)
        }
    }
    
    func limitVideoPlayers(maxCount: Int = 20) {
        let playerCount = MediaWebViewCache.shared.getVideoPlayerCount()
        if playerCount > maxCount {
            print("DEBUG: Limiting video players to \(maxCount) (current: \(playerCount))")
            // This would need more sophisticated logic to determine which players to remove
        }
    }
    
    func cleanup() {
        preloadedVideos.removeAll()
        preloadQueue.removeAll()
        isPreloading = false
        print("DEBUG: Cleaned up VideoPreloader")
    }
    
    deinit {
        cleanup()
    }
}

// MARK: - Performance Optimizer
class PerformanceOptimizer {
    static let shared = PerformanceOptimizer()
    
    private let maxCachedVideos = 20
    private let maxIdleVideos = 10
    private let maxLaserVideos = 10
    
    private init() {}
    
    // MARK: - Memory Management
    func cleanupExcessVideos() {
        let cache = MediaWebViewCache.shared
        
        if cache.getWebViewCount() > maxCachedVideos {
            _ = cache.getWebViewCount() - maxCachedVideos
            // This would need access to the actual cache dictionaries
            // For now, we'll rely on the cache's own cleanup mechanisms
        }
    }
    
    func optimizeForLargeGrid() {
        for (_, player) in MediaWebViewCache.shared.getAllVideoPlayers() {
            player.currentItem?.preferredForwardBufferDuration = 0.5
            player.automaticallyWaitsToMinimizeStalling = false
        }
        
        cleanupExcessVideos()
    }
    
    func optimizeForLaserAnimations() {
        for (_, player) in MediaWebViewCache.shared.getAllVideoPlayers() {
            player.currentItem?.preferredForwardBufferDuration = 0.1
            player.automaticallyWaitsToMinimizeStalling = false
            // Set volume from settings (video players should respect volume slider)
            player.volume = Float(SettingsManager.shared.volume)
        }
        
        pauseNonEssentialPlayers()
        
        for (_, playerLayer) in MediaWebViewCache.shared.getAllPlayerLayers() {
            playerLayer.shouldRasterize = true
            playerLayer.rasterizationScale = 0.5
        }
    }
    
    func pauseNonEssentialPlayers() {
        for (mediaName, player) in MediaWebViewCache.shared.getAllVideoPlayers() {
            if !mediaName.contains("Laser") && !mediaName.contains("laser") {
                player.pause()
            }
        }
    }
    
    func resumeAllPlayers() {
        for (mediaName, player) in MediaWebViewCache.shared.getAllVideoPlayers() {
            if !mediaName.contains("Background") {
                continue
            }
            player.play()
        }
    }
    
    func reduceVideoQualityForPerformance() {
        for (_, playerLayer) in MediaWebViewCache.shared.getAllPlayerLayers() {
            playerLayer.shouldRasterize = true
            playerLayer.rasterizationScale = 0.5
            playerLayer.opacity = 1.0
        }
    }
    
    func cleanupUnusedVideoPlayers() {
        var cleanedCount = 0
        
        for (mediaName, player) in MediaWebViewCache.shared.getAllVideoPlayers() {
            if player.rate == 0 {
                if mediaName.contains("Laser") || mediaName.contains("laser") {
                    MediaWebViewCache.shared.cleanupVideoPlayer(for: mediaName)
                    cleanedCount += 1
                }
            }
        }
        
        if cleanedCount > 0 {
            print("DEBUG: Cleaned up \(cleanedCount) unused video players")
        }
    }
    
    func clearStaleVideoPlayers() {
        var clearedCount = 0
        
        for (mediaName, player) in MediaWebViewCache.shared.getAllVideoPlayers() {
            if player.rate == 0 {
                if mediaName.contains("Laser") || mediaName.contains("laser") {
                    MediaWebViewCache.shared.cleanupVideoPlayer(for: mediaName)
                    clearedCount += 1
                }
            }
        }
        
        if clearedCount > 0 {
            print("DEBUG: Cleared \(clearedCount) stale video players")
        }
    }
    
    func limitVideoPlayers(maxCount: Int = 20) {
        let playerCount = MediaWebViewCache.shared.getVideoPlayerCount()
        if playerCount > maxCount {
            print("DEBUG: Limiting video players to \(maxCount) (current: \(playerCount))")
            // This would need more sophisticated logic to determine which players to remove
        }
    }
} 
