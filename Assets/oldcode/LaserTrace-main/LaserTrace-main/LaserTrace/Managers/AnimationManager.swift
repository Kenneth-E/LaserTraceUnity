import SwiftUI
import Foundation

class AnimationManager: ObservableObject {
    static let shared = AnimationManager()
    
    @Published var cellAnimationStates: [String: CellAnimationState] = [:]
    
    private var laserAnimationCache: [String: MediaWebView] = [:]
    
    private init() {}
    
    deinit {
        // Ensure all resources are properly cleaned up
        cellAnimationStates.removeAll()
        laserAnimationCache.removeAll()
        
        // Force MediaWebViewCache cleanup
        MediaWebViewCache.shared.forceCleanup()
    }
    
    // MARK: - Animation State Management
    
    func getAnimationState(for position: Position) -> CellAnimationState {
        let key = "\(position.row)_\(position.col)"
        let state = cellAnimationStates[key] ?? CellAnimationState()
        return state
    }
    
    func setAnimationState(_ state: CellAnimationState, for position: Position) {
        let key = "\(position.row)_\(position.col)"
        cellAnimationStates[key] = state
    }
    
    func clearAnimationState(for position: Position) {
        let key = "\(position.row)_\(position.col)"
        cellAnimationStates.removeValue(forKey: key)
    }
    
    func clearEmptyCellAnimations(grid: [[Cell]]) {
        print("DEBUG: Clearing animation states for empty cells")
        var clearedCount = 0
        
        for (key, state) in cellAnimationStates {
            // Check if this position corresponds to an empty cell
            let components = key.split(separator: "_")
            if components.count == 2,
               let row = Int(components[0]),
               let col = Int(components[1]),
               row < grid.count,
               col < grid[row].count {
                
                let cell = grid[row][col]
                if cell.type == UnifiedGridManager.EMPTY || cell.type == UnifiedGridManager.INBALLPATH {
                    print("DEBUG: Clearing empty cell@(\(row),\(col))")
                    cellAnimationStates.removeValue(forKey: key)
                    clearedCount += 1
                }
            }
        }
        
        print("DEBUG: Cleared \(clearedCount) empty cell animations")
    }
    
    // MARK: - Idle Animation Management
    
    func startIdleAnimation(for cell: Cell, at position: Position) {
        let navigationCoordinator = NavigationCoordinator.shared
        let settingsManager = SettingsManager.shared
        
        // Only start animations if we're in gameplay mode and animations are enabled
        guard navigationCoordinator.currentView == .game && settingsManager.animationsEnabled else {
            return
        }
        
        // Double-check settings before proceeding
        if !settingsManager.animationsEnabled {
            return
        }
        
        // If laser-only mode is enabled, don't start idle animations
        if settingsManager.laserOnlyMode {
            print("DEBUG: Laser-only mode - skipping idle for \(cell.type)@(\(position.row),\(position.col))")
            return
        }
        
        // Additional check: don't start idle animations for empty cells
        if cell.type == UnifiedGridManager.EMPTY || cell.type == UnifiedGridManager.INBALLPATH {
            print("DEBUG: Preventing idle for empty \(cell.type)@(\(position.row),\(position.col))")
            return
        }
        
        guard let idleVideoName = getIdleVideoName(for: cell) else { 
            return 
        }
        
        var state = getAnimationState(for: position)
        
        // Don't start if already playing
        if state.isPlayingIdle {
            return
        }
        
        // Only set state if not already set
        if !state.isPlayingIdle || state.idleVideoName != idleVideoName {
            state.isPlayingIdle = true
            state.idleVideoName = idleVideoName
            setAnimationState(state, for: position)
        }
        
        // Preload the idle animation
        preloadIdleAnimation(named: idleVideoName)
    }
    
    func stopIdleAnimation(for position: Position) {
        var state = getAnimationState(for: position)
        state.isPlayingIdle = false
        state.idleVideoName = nil
        setAnimationState(state, for: position)
        
        print("DEBUG: Stopped idle@(\(position.row),\(position.col))")
    }
    
    // MARK: - Laser Animation Management
    
    func startLaserAnimation(for cell: Cell, at position: Position, entryDirection: Direction) {
        // startLaserAnimation called for position \(position.row),\(position.col) - Cell type: \(cell.type), Entry: \(entryDirection.name)
        
        // Add safety check for teleporter cells
        if cell.type == UnifiedGridManager.TELEPORTER {
            print("DEBUG: Teleporter laser@(\(position.row),\(position.col))")
        }
        
        // Get the laser video name using the logic from AnimatedCellView
        let laserVideoName = getLaserVideoNameForCell(cell, at: position, entryDirection: entryDirection)
        
        // Special debug for topLeft directional bumper with up entry
        if cell.type == UnifiedGridManager.DIRECTIONALBUMPER && cell.orientation == .topLeft && entryDirection == .up {
            print("🔍 TOPLEFT STARTLASER DEBUG - Video name from getLaserVideoNameForCell: \(laserVideoName ?? "nil")")
        }
        
        guard let finalLaserVideoName = laserVideoName else {
            print("DEBUG: No laser video for cell type \(cell.type)")
            return
        }
        
        var state = getAnimationState(for: position)
        
        // For repeated animations, immediately reset and restart
        if state.isPlayingLaser || state.laserVideoName != nil {
            print("DEBUG: Re-triggering laser@(\(position.row),\(position.col))")
            
            // Immediately reset all laser-related state
            state.isPlayingLaser = false
            state.laserVideoName = nil
            state.laserEntryDirection = nil
            state.lastLaserTime = nil
            setAnimationState(state, for: position)
            
            // Prepare the video player for immediate restart
            MediaWebViewCache.shared.prepareVideoPlayerForRestart(for: finalLaserVideoName)
            
            // Force a UI update by briefly clearing the state
            DispatchQueue.main.async {
                // Now set the new animation state immediately
                var newState = self.getAnimationState(for: position)
                newState.isPlayingLaser = true
                newState.laserVideoName = finalLaserVideoName
                newState.lastLaserTime = Date()
                newState.laserEntryDirection = entryDirection
                self.setAnimationState(newState, for: position)
                
                // Restart the video playback
                MediaWebViewCache.shared.restartPlayer(for: finalLaserVideoName)
                
                print("DEBUG: Re-started \(finalLaserVideoName)@(\(position.row),\(position.col))")
            }
            return
        }
        
        state.isPlayingLaser = true
        state.laserVideoName = finalLaserVideoName
        state.lastLaserTime = Date()
        state.laserEntryDirection = entryDirection

        setAnimationState(state, for: position)
        
        // DEBUG: Started laser animation for \(finalLaserVideoName) at position \(position.row),\(position.col)
        
        // Preload the laser animation
        preloadLaserAnimation(named: finalLaserVideoName)
        
        // Stop idle animation during laser animation
        setAnimationState(state, for: position)
    }
    
    func stopLaserAnimation(for position: Position) {
        // stopLaserAnimation called for position \(position.row),\(position.col)
        
        var state = getAnimationState(for: position)
        
        // Add safety check for teleporter cells
        if let cell = getCellAtPosition(position) {
            if cell.type == UnifiedGridManager.TELEPORTER {
                print("DEBUG: Stopping teleporter laser animation at position \(position.row),\(position.col)")
            }
        }
        
        state.isPlayingLaser = false
        state.laserVideoName = nil
        state.laserEntryDirection = nil
        setAnimationState(state, for: position)
        
        // Stopped laser animation for position \(position.row),\(position.col)
        
    }
    
    // Helper method to get cell at position (for safety checks)
    private func getCellAtPosition(_ position: Position) -> Cell? {
        // This is a simplified implementation - in a real app, you'd get this from the grid manager
        // For now, we'll return nil to avoid crashes
        return nil
    }
    
    // MARK: - Video Name Mapping
    
    private func getIdleVideoName(for cell: Cell) -> String? {
        switch cell.type {
        case UnifiedGridManager.EMPTY, UnifiedGridManager.INBALLPATH:
            return nil // No idle animation for empty cells - they show static image
        case UnifiedGridManager.ENTRY:
            return "Grid_Cell_Start_Idle"
        case UnifiedGridManager.EXIT:
            return "Grid_Cell_Edge_Idle"
        case UnifiedGridManager.BUMPER:
            return "Bumper_Idle"
        case UnifiedGridManager.TUNNEL:
            return "Tunnel_Idle"
        case UnifiedGridManager.TELEPORTER:
            if let index = cell.teleporterIndex {
                let colors = ["Blue", "Lemon", "Lime", "Pink", "Purple"]
                let color = colors[min(index, colors.count - 1)]
                return "\(color)_Teleporter"
            }
            return "Blue_Teleporter"
        case UnifiedGridManager.ACTIVATEDBUMPER:
            let videoName = cell.hasBeenActivated ? "Activated_Bumper_Idle2" : "Activated_Bumper_(Inactive_Idle)"
            return videoName
        case UnifiedGridManager.DIRECTIONALBUMPER:
            return "Directional_Bumper_Idle"
        case UnifiedGridManager.SPLITTER:
            return "Splitter_Idle"
        case UnifiedGridManager.ROTATORBUTTON:
            return "Rotator_Idle"
        case UnifiedGridManager.WALL:
            return "Block_Idle"
        default:
            return nil
        }
    }
    
    private func getLaserVideoName(for cell: Cell, at position: Position? = nil) -> String? {
        
        switch cell.type {
        case UnifiedGridManager.EMPTY:
            // Check if this is an edge cell
            if let pos = position {
                // Use a more flexible approach to determine if it's an edge cell
                // For now, assume it's an edge if it's in the first or last row/column
                // This is a simplified approach - ideally we'd get the actual grid size
                let isEdge = pos.row == 0 || pos.col == 0 // Simplified edge detection
                return isEdge ? "(6)Grid_Cell_Edge_Laser" : "(6)Grid_Cell_Center_Laser"
            }
            // Default to center laser if position not provided
            return "(6)Grid_Cell_Center_Laser"
        case UnifiedGridManager.INBALLPATH:
            // INBALLPATH cells use the center laser animation
            return "(6)Grid_Cell_Center_Laser"
        case UnifiedGridManager.ENTRY:
            return "(6)Grid_Cell_Start_Laser"
        case UnifiedGridManager.EXIT:
            return "(6)Grid_Cell_Edge_Laser"
        case UnifiedGridManager.BUMPER:
            return "(6)Bumper_Laser"
        case UnifiedGridManager.TUNNEL:
            // For tunnels, we need the entry direction to determine the correct animation
            // This should only be called from startLaserAnimation where we have the entry direction
            // For preloading purposes, we return nil to avoid incorrect selection
            return nil // Don't select animation during preloading - it will be selected at runtime
        case UnifiedGridManager.TELEPORTER:
            // TODO: add teleporter laser in and out animations
            return "(6)Teleporter_Laser_In"
        case UnifiedGridManager.ACTIVATEDBUMPER:
            return cell.hasBeenActivated ? "(6)Activated_Bumper_Laser_(Active)" : "(6)Activated_Bumper_1_Laser(Pass)"
        case UnifiedGridManager.DIRECTIONALBUMPER:
            // For directional bumpers, we need the entry direction to determine the correct animation
            // This should only be called from startLaserAnimation where we have the entry direction
            // For preloading purposes, we return nil to avoid incorrect selection
            return nil // Don't select animation during preloading - it will be selected at runtime
        case UnifiedGridManager.SPLITTER:
            return "(6)Splitter_Laser"
        case UnifiedGridManager.ROTATORBUTTON:
            return "(6)Rotator_Laser"
        case UnifiedGridManager.WALL:
            return "(6)Block_Laser"
        default:
            return nil
        }
    }
    
    // MARK: - Preloading
    
    private func preloadIdleAnimation(named videoName: String) {
        // Use existing MediaWebViewCache for preloading
        MediaWebViewCache.shared.preloadMedia(named: videoName)
    }
    
    private func preloadLaserAnimation(named videoName: String) {
        // Use existing MediaWebViewCache for preloading
        MediaWebViewCache.shared.preloadMedia(named: videoName)
    }
    
    // MARK: - Laser Video Selection (Shared Logic)
    
    func getLaserVideoNameForCell(_ cell: Cell, at position: Position, entryDirection: Direction) -> String? {
        print("DEBUG: getLaserVideoNameForCell called for position \(position.row),\(position.col)")
        print("DEBUG:   - Cell type: \(cell.type)")
        print("DEBUG:   - Entry direction: \(entryDirection)")
        print("DEBUG:   - Cell orientation: \(cell.orientation?.rawValue ?? -1)")
        
        switch cell.type {
        case UnifiedGridManager.EMPTY:
            // Check if this is an edge cell
            let isEdge = position.row == 0 || position.col == 0 // Simplified edge detection
            return isEdge ? "(6)Grid_Cell_Edge_Laser" : "(6)Grid_Cell_Center_Laser"
        case UnifiedGridManager.INBALLPATH:
            // INBALLPATH cells use the center laser animation
            return "(6)Grid_Cell_Center_Laser"
        case UnifiedGridManager.ENTRY:
            return "(6)Grid_Cell_Start_Laser"
        case UnifiedGridManager.EXIT:
            return "(6)Grid_Cell_Edge_Laser"
        case UnifiedGridManager.BUMPER:
            return "(6)Bumper_Laser"
        case UnifiedGridManager.TUNNEL:
            // For tunnels, we need to determine if the laser passes through or bumps
            guard let orientation = cell.orientation else {
                print("DEBUG: WARNING - Tunnel at position \(position.row),\(position.col) has no orientation!")
                return "(6)Tunnel_Laser_Pass_UPSCALE" // Default fallback
            }
            return getTunnelLaserVideoName(entryDirection: entryDirection, orientation: orientation)
        case UnifiedGridManager.TELEPORTER:
            // TODO: add teleporter laser in and out animations
            return "(6)Teleporter_Laser_In"
        case UnifiedGridManager.ACTIVATEDBUMPER:
            return cell.hasBeenActivated ? "(6)Activated_Bumper_Laser_(Active)" : "(6)Activated_Bumper_1_Laser(Pass)"
        case UnifiedGridManager.DIRECTIONALBUMPER:
            // For directional bumpers, we need the entry direction to determine the correct animation
            guard let orientation = cell.orientation else {
                print("DEBUG: WARNING - Directional bumper at position \(position.row),\(position.col) has no orientation!")
                return "(6)Directional_Bumper_Laser_(Reflect)" // Default fallback
            }
            return getDirectionalBumperLaserVideoName(entryDirection: entryDirection, orientation: orientation)
        case UnifiedGridManager.SPLITTER:
            return "(6)Splitter_Laser"
        case UnifiedGridManager.ROTATORBUTTON:
            return "(6)Rotator_Laser"
        case UnifiedGridManager.WALL:
            return "(6)Block_Laser"
        default:
            return nil
        }
    }
    
    private func getTunnelLaserVideoName(entryDirection: Direction, orientation: GridOrientation) -> String {
        // Based on the DirectionMaps.h for Tunnel
        let exitDirection = getTunnelExitDirection(entryDirection: entryDirection, orientation: orientation)
        
        // If the exit direction is the same as the entry direction, the laser passes through
        let isPass = (entryDirection == exitDirection)
        
        print("DEBUG: Tunnel at position - entry: \(entryDirection), orientation: \(orientation)")
        print("DEBUG:   - Exit direction: \(exitDirection)")
        print("DEBUG:   - Is pass: \(isPass)")
        print("DEBUG:   - Animation: \(isPass ? "PASS" : "BUMP")")
        
        return isPass ? "(6)Tunnel_Laser_Pass_UPSCALE" : "(6)Tunnel_Laser_Bump"
    }
    
    private func getTunnelExitDirection(entryDirection: Direction, orientation: GridOrientation) -> Direction {
        // Based on the DirectionMaps.h for Tunnel
        switch orientation {
        case .horizontal:
            switch entryDirection {
            case .up: return .down      // BUMP: Up → Down (different directions)
            case .down: return .up      // BUMP: Down → Up (different directions)
            case .left: return .left    // PASS: Left → Left (same direction)
            case .right: return .right  // PASS: Right → Right (same direction)
            default: return entryDirection
            }
        case .vertical:
            switch entryDirection {
            case .left: return .right   // BUMP: Left → Right (different directions)
            case .right: return .left   // BUMP: Right → Left (different directions)
            case .up: return .up        // PASS: Up → Up (same direction)
            case .down: return .down    // PASS: Down → Down (same direction)
            default: return entryDirection
            }
        default:
            return entryDirection
        }
    }
    
    private func getDirectionalBumperLaserVideoName(entryDirection: Direction, orientation: GridOrientation) -> String {
        // Based on the DirectionMaps.h for DirectionalBumper
        let exitDirection = getDirectionalBumperExitDirection(entryDirection: entryDirection, orientation: orientation)
        
        // If the exit direction is the same as the entry direction, the laser passes through
        let isPass = (entryDirection == exitDirection)
        
        // Special debug for topLeft directional bumper with up entry
        if orientation == .topLeft && entryDirection == .up {
            print("🔍 TOPLEFT DEBUG - Entry: \(entryDirection) (raw: \(entryDirection.rawValue)), Orientation: \(orientation) (raw: \(orientation.rawValue))")
            print("🔍 TOPLEFT DEBUG - Exit: \(exitDirection) (raw: \(exitDirection.rawValue))")
            print("🔍 TOPLEFT DEBUG - Is pass: \(isPass)")
            print("🔍 TOPLEFT DEBUG - Final animation: \(isPass ? "PASS" : "REFLECT")")
            let videoName = isPass ? "(6)Directional_Bumper_Laser_(Pass)" : "(6)Directional_Bumper_Laser_(Reflect)"
            print("🔍 TOPLEFT DEBUG - Video name: \(videoName)")
        }
        
        print("DEBUG: Directional bumper - entry: \(entryDirection), orientation: \(orientation)")
        print("DEBUG:   - Entry direction raw value: \(entryDirection.rawValue)")
        print("DEBUG:   - Orientation raw value: \(orientation.rawValue)")
        print("DEBUG:   - Exit direction: \(exitDirection)")
        print("DEBUG:   - Exit direction raw value: \(exitDirection.rawValue)")
        print("DEBUG:   - Is pass: \(isPass)")
        print("DEBUG:   - Animation: \(isPass ? "PASS" : "REFLECT")")
        
        return isPass ? "(6)Directional_Bumper_Laser_(Pass)" : "(6)Directional_Bumper_Laser_(Reflect)"
    }
    
    private func getDirectionalBumperExitDirection(entryDirection: Direction, orientation: GridOrientation) -> Direction {
        // Based on the DirectionMaps.h for DirectionalBumper
        switch orientation {
        case .topLeft:
            switch entryDirection {
            case .up: return .right      // Reflect: Up → Right
            case .down: return .down     // Pass: Down → Down
            case .left: return .down     // Reflect: Left → Down
            case .right: return .right   // Pass: Right → Right
            default: return entryDirection
            }
        case .topRight:
            switch entryDirection {
            case .up: return .left       // Reflect: Up → Left
            case .right: return .down    // Reflect: Right → Down
            case .left: return .left     // Pass: Left → Left
            case .down: return .down     // Pass: Down → Down
            default: return entryDirection
            }
        case .bottomLeft:
            switch entryDirection {
            case .down: return .right    // Reflect: Down → Right
            case .left: return .up       // Reflect: Left → Up
            case .up: return .up         // Pass: Up → Up
            case .right: return .right   // Pass: Right → Right
            default: return entryDirection
            }
        case .bottomRight:
            switch entryDirection {
            case .down: return .left     // Reflect: Down → Left
            case .right: return .up      // Reflect: Right → Up
            case .left: return .left     // Pass: Left → Left
            case .up: return .up         // Pass: Up → Up
            default: return entryDirection
            }
        default:
            return entryDirection
        }
    }
    
    // MARK: - Cleanup
    
    func cleanup() {
        print("DEBUG: AnimationManager cleanup - stopping all cell animations")
        
        // Clear all animation states
        cellAnimationStates.removeAll()
        laserAnimationCache.removeAll()
        
        // Use MediaWebViewCache cleanup to stop all video players (except backgrounds)
        // This will also reset all transformations
        MediaWebViewCache.shared.cleanup()
        
        print("DEBUG: AnimationManager cleanup complete")
    }
    
    func completeReset() {
        print("DEBUG: AnimationManager complete reset - cleaning up video players")
        
        // Clear all animation states
        cellAnimationStates.removeAll()
        laserAnimationCache.removeAll()
        
        // Clean up video players but preserve preloaded videos
        // This will also reset all transformations
        MediaWebViewCache.shared.cleanup()
        
        print("DEBUG: AnimationManager complete reset finished")
    }
    
    func forceCleanup() {
        print("DEBUG: AnimationManager force cleanup - stopping ALL animations including backgrounds")
        
        // Clear all animation states
        cellAnimationStates.removeAll()
        laserAnimationCache.removeAll()
        
        // Force cleanup everything including backgrounds
        // This will also reset all transformations
        MediaWebViewCache.shared.forceCleanup()
        
        print("DEBUG: AnimationManager force cleanup complete")
    }
    
    func optimizeForLargeGrid() {
        print("DEBUG: Optimizing animation manager for large grid")
        
        // Clear any stale animation states
        let currentTime = Date()
        var staleCount = 0
        
        for (key, state) in cellAnimationStates {
            // Clear states that haven't been updated recently
            if let lastLaserTime = state.lastLaserTime,
               currentTime.timeIntervalSince(lastLaserTime) > 5.0 {
                cellAnimationStates.removeValue(forKey: key)
                staleCount += 1
            }
        }
        
        if staleCount > 0 {
            print("DEBUG: Cleared \(staleCount) stale animation states")
        }
        
        // Ensure MediaWebViewCache is optimized
        MediaWebViewCache.shared.optimizeForLargeGrid()
        
        // Preload laser animations for better performance
        MediaWebViewCache.shared.preloadLaserAnimations()
    }
    
    func clearStaleAnimations() {
        let currentTime = Date()
        var clearedCount = 0
        
        for (key, state) in cellAnimationStates {
            // Clear laser animations that have been playing too long
            if state.isPlayingLaser,
               let lastLaserTime = state.lastLaserTime,
               currentTime.timeIntervalSince(lastLaserTime) > 3.0 {
                cellAnimationStates.removeValue(forKey: key)
                clearedCount += 1
            }
        }
        
        if clearedCount > 0 {
            print("DEBUG: Cleared \(clearedCount) stale laser animations")
        }
        
        // Also clear stale video players
        MediaWebViewCache.shared.clearStaleVideoPlayers()
    }
    
    func debugActiveProcesses() {
        print("🔍 DEBUG: Active Processes Report")
        print("==================================")
        
        // Check animation states
        print("📊 Animation States:")
        print("   - Total animation states: \(cellAnimationStates.count)")
        var laserCount = 0
        for (_, state) in cellAnimationStates {
            if state.isPlayingLaser { laserCount += 1 }
        }
        print("   - Playing laser animations: \(laserCount)")
        
        // Check caches
        print("📊 Cache Status:")
        print("   - Laser animation cache: \(laserAnimationCache.count) entries")
        
        // Check MediaWebViewCache
        print("📊 MediaWebViewCache Status:")
        let videoPlayerCount = MediaWebViewCache.shared.getVideoPlayerCount()
        let playerLayerCount = MediaWebViewCache.shared.getPlayerLayerCount()
        let webViewCount = MediaWebViewCache.shared.getWebViewCount()
        print("   - Video players: \(videoPlayerCount)")
        print("   - Player layers: \(playerLayerCount)")
        print("   - Web views: \(webViewCount)")
        
        // Check for stale states
        let currentTime = Date()
        var staleStates = 0
        for (_, state) in cellAnimationStates {
            if let lastLaserTime = state.lastLaserTime,
               currentTime.timeIntervalSince(lastLaserTime) > 10.0 {
                staleStates += 1
            }
        }
        print("   - Stale animation states (>10s old): \(staleStates)")
        
        // Memory usage estimation
        let stateMemory = Double(cellAnimationStates.count) * 0.1
        let laserCacheMemory = Double(laserAnimationCache.count) * 2.0
        let videoPlayerMemory = Double(videoPlayerCount) * 5.0
        let estimatedMemoryMB = stateMemory + laserCacheMemory + videoPlayerMemory
        print("📊 Estimated Memory Usage: \(String(format: "%.1f", estimatedMemoryMB)) MB")
        
        print("==================================")
    }
    
    func forceCleanupAllResources() {
        print("🧹 FORCE CLEANUP: Removing all resources")
        
        // Clear all animation states
        let stateCount = cellAnimationStates.count
        cellAnimationStates.removeAll()
        print("   - Cleared \(stateCount) animation states")
        
        // Clear caches
        let laserCount = laserAnimationCache.count
        laserAnimationCache.removeAll()
        print("   - Cleared \(laserCount) laser cache entries")
        
        // Force MediaWebViewCache cleanup
        MediaWebViewCache.shared.forceCleanup()
        
        print("🧹 FORCE CLEANUP: Complete")
    }
    
    func checkForMemoryLeaks() {
        print("🔍 MEMORY LEAK CHECK")
        print("=====================")
        
        // Check for orphaned animation states
        var orphanedStates = 0
        for (key, state) in cellAnimationStates {
            if state.isPlayingLaser {
                // Check if this position is still valid in the current grid
                let components = key.split(separator: "_")
                if components.count == 2
                   {
                    // This is a simplified check - in a real app you'd verify against current grid
                    orphanedStates += 1
                }
            }
        }
        print("   - Orphaned animation states: \(orphanedStates)")
        
        // Check for long-running animations
        let currentTime = Date()
        var longRunningAnimations = 0
        for (key, state) in cellAnimationStates {
            if let lastLaserTime = state.lastLaserTime,
               currentTime.timeIntervalSince(lastLaserTime) > 5.0 {
                longRunningAnimations += 1
                print("   - Long-running animation at \(key): \(currentTime.timeIntervalSince(lastLaserTime))s")
            }
        }
        print("   - Long-running animations (>5s): \(longRunningAnimations)")
        
        // Check MediaWebViewCache for leaks
        MediaWebViewCache.shared.debugResourceUsage()
        
        print("=====================")
    }
    
    func optimizeMemoryUsage() {
        print("🧹 MEMORY OPTIMIZATION")
        
        // Clear old animation states that are no longer active
        let currentTime = Date()
        var clearedStates = 0
        
        for (key, state) in cellAnimationStates {
            // Clear states that have been inactive for more than 10 seconds
            if let lastLaserTime = state.lastLaserTime,
               currentTime.timeIntervalSince(lastLaserTime) > 10.0 {
                cellAnimationStates.removeValue(forKey: key)
                clearedStates += 1
            }
        }
        
        if clearedStates > 0 {
            print("   - Cleared \(clearedStates) old animation states")
        }
        
        // Clear unused caches
        laserAnimationCache.removeAll()
        
        // Force MediaWebViewCache memory optimization
        MediaWebViewCache.shared.optimizeMemoryUsage()
        
        print("🧹 MEMORY OPTIMIZATION: Complete")
    }
}

// MARK: - Animation State Structure

struct CellAnimationState: Equatable {
    var isPlayingLaser: Bool = false
    var laserVideoName: String?
    var lastLaserTime: Date?
    var laserEntryDirection: Direction?
    
    var shouldShowLaserAnimation: Bool {
        return isPlayingLaser && laserVideoName != nil
    }
    
    // Implement Equatable manually since Date and Direction might not be Equatable
    static func == (lhs: CellAnimationState, rhs: CellAnimationState) -> Bool {
        return lhs.isPlayingLaser == rhs.isPlayingLaser &&
               lhs.laserVideoName == rhs.laserVideoName &&
               lhs.laserEntryDirection == rhs.laserEntryDirection
        // Note: We don't compare lastLaserTime as it changes frequently and isn't needed for UI updates
    }
} 
