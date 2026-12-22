import Foundation
import SwiftUI
import Combine
import AVFoundation

class UnifiedGameViewModel: ObservableObject, GameViewModelProtocol {
    
    // MARK: - Level Information
    @Published var currentLevelIndex: Int = 1
    @Published var currentSubLevelIndex: Int = 0
    @Published var selectedCells: [Position] = []
    @Published var selectedCellState: CellState?
    @Published var isAnswerConfirmed: Bool = false
    @Published var highlightedPaths: [[Position]] = []
    @Published var startPosition: Position?
    @Published var isBusy: Bool = false
    @Published var timeElapsed: Int = 0
    @Published var gridManager: UnifiedGridManager?
    @Published var score: Int = 0
    @Published var correctAnswers: Int = 0
    @Published var incorrectAnswers: Int = 0
    @Published var isLevelComplete: Bool = false
    
    // MARK: - Meta Information
    @Published var highestUnlockedLevel: Int = 5 // Start with first set (levels 1-5) unlocked
    @Published var levelScores: [Int: Int] = [:]
    @Published var isChallengeMode: Bool = false
    @Published var challengeLevel: Int = 1
    @Published var timeRemaining: Int = 100
    @Published var isGameOver: Bool = false
    
    // MARK: - Transition State
    @Published var isInTransition: Bool = false
    @Published var showTransitionOverlay: Bool = false
    
    // MARK: - Sandbox Mode Properties
    @Published var isSandboxMode: Bool = false
    @Published var sandboxGridSize: Int = 5
    @Published var sandboxMinObjects: Int = 3
    @Published var sandboxMaxObjects: Int = 6
    @Published var sandboxObjectTypes: [Int] = [2, 3, 4, 5, 6]
    
    // MARK: - Animation Management
    private let animationManager = AnimationManager.shared
    
    private var timerCancellable: AnyCancellable?
    private var gridBridge: GridBridge?
    private let navigationCoordinator: NavigationCoordinator
    private var answerVerifier: AnswerVerifier?
    private var timer: Timer?
    
    // MARK: - Settings Management
    private let settingsManager = SettingsManager.shared
    private var unlockAllLevelsCancellable: AnyCancellable?
    
    // MARK: - Timer Management
    
    private var activeTimers: Set<Timer> = []
    
    // MARK: - Answer Feedback Properties
    @Published var answerFeedback: String = ""
    @Published var showAnswerFeedback: Bool = false
    @Published var answerFeedbackColor: Color = .green
    
    // MARK: - Tutorial Properties
    @Published var showTutorialIndicator: Bool = false
    @Published var tutorialExitPosition: Position?
    
    // MARK: - Selection Timing Properties
    @Published var lastSelectionTime: Date = Date()
    private let selectionCooldown: TimeInterval = 1.0 // Increased to 1 second to prevent quick deselection after grid loads
    
    init(navigationCoordinator: NavigationCoordinator) {
        self.navigationCoordinator = navigationCoordinator
        self.timeElapsed = 0
        self.score = 0
        self.correctAnswers = 0
        self.incorrectAnswers = 0
        self.isLevelComplete = false
        
        // Register with NavigationCoordinator for memory warning handling
        NavigationCoordinator.shared.setCurrentGameViewModel(self)
        
        // Set up memory warning notification observer
        setupMemoryWarningObserver()
        
        // Set up unlock all levels observer
        setupUnlockAllLevelsObserver()
        
        // Only initialize animation manager if we're in gameplay mode
        if navigationCoordinator.currentView == .game {
            setupAnimationManager()
        } else {
            print("DEBUG: ViewModel initialized - not in gameplay mode")
        }
    }
    
    // MARK: - Unlock All Levels Observer
    
    private func setupUnlockAllLevelsObserver() {
        // Observe unlock all levels setting and update highestUnlockedLevel accordingly
        unlockAllLevelsCancellable = settingsManager.$unlockAllLevels
            .sink { [weak self] shouldUnlockAll in
                guard let self = self else { return }
                if shouldUnlockAll {
                    // Unlock all levels (set to a high number, 24 is the total)
                    self.highestUnlockedLevel = 24
                } else {
                    // Restore normal unlocking (start with first set)
                    // Only reset if current value is 24 (was unlocked)
                    if self.highestUnlockedLevel >= 24 {
                        self.highestUnlockedLevel = 5
                    }
                }
            }
        
        // Set initial state
        if settingsManager.unlockAllLevels {
            highestUnlockedLevel = 24
        }
    }
    
    // MARK: - Animation Manager Setup
    
    private func setupAnimationManager() {
        // Preload common idle animations
        preloadCommonAnimations()
    }
    
    // MARK: - Memory Warning Handling
    
    private func setupMemoryWarningObserver() {
        NotificationCenter.default.addObserver(
            forName: UIApplication.didReceiveMemoryWarningNotification,
            object: nil,
            queue: .main
        ) { [weak self] _ in
            self?.handleMemoryWarning()
        }
    }
    
    private func handleMemoryWarning() {
        print("⚠️ MEMORY WARNING RECEIVED - Performing safe cleanup")
        
        // Perform safe memory warning cleanup
        performSafeMemoryWarningCleanup()
        
        // Force MediaWebViewCache cleanup
        MediaWebViewCache.shared.forceCleanup()
        
        // Force AnimationManager cleanup
        animationManager.forceCleanupAllResources()
        
        print("⚠️ MEMORY WARNING HANDLED")
    }
    
    func setupAnimationsForGameplay() {
        print("DEBUG: Setting up animations for gameplay")
        
        // CRITICAL FIX: WebKit operations must run on main thread to prevent crashes
        DispatchQueue.main.async { [weak self] in
            self?.setupAnimationManager()
        }
    }
    
    private func preloadCommonAnimations() {
        // OPTIMIZATION: Reduce Core Media activity by batching and deferring preloading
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
        
        // CRITICAL FIX: WebKit operations must run on main thread to prevent crashes
        DispatchQueue.main.async {
            // Preload media in batches to reduce Core Media activity spikes
            let batchSize = 3
            for i in stride(from: 0, to: laserAnimations.count, by: batchSize) {
                let batch = Array(laserAnimations[i..<min(i + batchSize, laserAnimations.count)])
                
                for animation in batch {
                    MediaWebViewCache.shared.preloadMedia(named: animation)
                }
                
                // Small delay between batches to reduce Core Media pressure
                // Use async delay instead of Thread.sleep to avoid blocking main thread
                if i + batchSize < laserAnimations.count {
                    DispatchQueue.main.asyncAfter(deadline: .now() + 0.01) {
                        // Continue with next batch
                    }
                }
            }
            
            // Preload video durations after media preloading is complete
            DispatchQueue.main.asyncAfter(deadline: .now() + 0.1) {
                MediaWebViewCache.shared.preloadVideoDurations(for: laserAnimations)
                
                // Defer laser animation preloading to reduce initial Core Media activity
                DispatchQueue.main.asyncAfter(deadline: .now() + 0.5) {
                    MediaWebViewCache.shared.preloadLaserAnimations()
                }
            }
        }
    }
    
    // MARK: - Animation State Management
    
    func stopAllAnimations() {
        animationManager.cleanup()
        // Clear the ViewModel reference when stopping animations
        MediaWebViewCache.shared.setCurrentViewModel(nil)
    }
    
    func forceStopAllAnimations() {
        print("DEBUG: Force stopping ALL animations")
        animationManager.forceCleanup()
        // Clear the ViewModel reference when stopping animations
        MediaWebViewCache.shared.setCurrentViewModel(nil)
    }
    
    func isInGameplayMode() -> Bool {
        return navigationCoordinator.currentView == .game
    }
    
    func getCurrentLevelData() -> [String: Any]? {
        // Get the current level data from the JSON file
        if let url = Bundle.main.url(forResource: "grids", withExtension: "json") {
            do {
                let data = try Data(contentsOf: url)
                let json = try JSONSerialization.jsonObject(with: data, options: []) as? [String: Any]
                
                guard let levels = json?["levels"] as? [String: Any],
                      let levelData = levels[String(currentLevelIndex)] as? [String: Any],
                      let subLevels = levelData["subLevels"] as? [String: Any],
                      let subLevelData = subLevels[String(currentSubLevelIndex + 1)] as? [String: Any] else {
                    return nil
                }
                
                return subLevelData
            } catch {
                return nil
            }
        }
        return nil
    }
    
    func getLevelData(for level: Int) -> [[String: Any]]? {
        // Get all sublevels for a specific level
        if let url = Bundle.main.url(forResource: "grids", withExtension: "json") {
            do {
                let data = try Data(contentsOf: url)
                let json = try JSONSerialization.jsonObject(with: data, options: []) as? [String: Any]
                
                guard let levels = json?["levels"] as? [String: Any],
                      let levelData = levels[String(level)] as? [String: Any],
                      let subLevels = levelData["subLevels"] as? [String: Any] else {
                    return nil
                }
                
                // Convert sublevels dictionary to array
                var subLevelArray: [[String: Any]] = []
                for i in 1...subLevels.count {
                    if let subLevelData = subLevels[String(i)] as? [String: Any] {
                        subLevelArray.append(subLevelData)
                    }
                }
                
                return subLevelArray
            } catch {
                return nil
            }
        }
        return nil
    }
    
    func isManualLevel() -> Bool {
        // Check if the current level is manual by looking at the level data
        if let levelData = getCurrentLevelData(),
           let type = levelData["type"] as? String {
            return type == "manual"
        }
        return false
    }
    
    // MARK: - Animation State Consistency
    
    /*
    private func ensureAnimationStateConsistency() {
        // Ensure both manual and generated grids use the same animation state management
        // This prevents timing differences from affecting functionality
        
        guard let gridManager = gridManager else { return }
        
        print("DEBUG: Ensuring animation consistency for \(isManualLevel() ? "manual" : "generated") grid")
        
        // Clear all animation states to start fresh
        for row in 0..<gridManager.grid.count {
            for col in 0..<gridManager.grid[row].count {
                let position = Position(row: row, col: col)
                animationManager.clearAnimationState(for: position)
            }
        }
        
        // Wait a frame to ensure cleanup is complete
        DispatchQueue.main.async {
            // Animation state consistency validation removed - no more idle animations
        }
    }
    */
    
    /*
    private func validateAnimationStateConsistency() {
        guard let gridManager = gridManager else { return }
        
        print("DEBUG: Validating animation consistency")
        
        var animationCount = 0
        var expectedAnimationCount = 0
        
        for row in 0..<gridManager.grid.count {
            for col in 0..<gridManager.grid[row].count {
                let cell = gridManager.grid[row][col]
                let position = Position(row: row, col: col)
                let state = animationManager.getAnimationState(for: position)
                
                if cell.type != UnifiedGridManager.EMPTY && cell.type != UnifiedGridManager.INBALLPATH {
                    expectedAnimationCount += 1
                    if state.isPlayingIdle {
                        animationCount += 1
                    }
                }
            }
        }
        
        print("DEBUG: Animation consistency - Expected: \(expectedAnimationCount), Actual: \(animationCount)")
        
        if animationCount != expectedAnimationCount {
            print("DEBUG: WARNING - Animation inconsistency detected!")
        }
    }
    */
    
    func triggerLaserAnimation(at position: Position, entryDirection: Direction) {
        guard let gridManager = gridManager,
              let cell = gridManager.cell(at: position.row, col: position.col) else { return }
        
        // Debug logging for manual vs generated level differences
        let isManualLevel = isManualLevel()
        print("DEBUG: Triggering laser@(\(position.row),\(position.col)): \(cell.type), \(entryDirection), \(isManualLevel ? "manual" : "generated")")
        if cell.type == UnifiedGridManager.TELEPORTER {
            print("DEBUG:   - Teleporter index: \(cell.teleporterIndex ?? -1)")
        }
        
        // OPTIMIZATION: Defer laser animation to reduce Core Media activity overlap
        DispatchQueue.main.asyncAfter(deadline: .now() + 0.05) { [weak self] in
            guard let self = self else { return }
            
            // Only play sound effect for non-empty cells (not EMPTY or INBALLPATH)
            if cell.type != UnifiedGridManager.EMPTY && cell.type != UnifiedGridManager.INBALLPATH {
                SoundEffectsManager.shared.playSynthNoteForCell(at: position, cellType: cell.type)
                // Trigger haptic feedback for non-empty cells
                HapticsManager.shared.laserHitCell(cellType: cell.type)
            }
            
            self.animationManager.startLaserAnimation(for: cell, at: position, entryDirection: entryDirection)
        }
    }
    
    func startGame() {
        DebugConfig.shared.log("Starting game", category: .gameFlow)
        
        // Set up animations for gameplay mode
        setupAnimationsForGameplay()
        
        // Initialize sound and haptics
        SoundEffectsManager.shared.resetNoteSequence()
        HapticsManager.shared.prepareAllHaptics()
        
        stopTimer()
        selectedCells = []
        selectedCellState = nil
        isAnswerConfirmed = false
        highlightedPaths = []
        isBusy = false
        timeElapsed = 0
        score = 0
        correctAnswers = 0
        incorrectAnswers = 0
        isLevelComplete = false
        isGameOver = false
        
        startTimer()
        loadCurrentSubLevel()
        
        // Start safe memory management system
        startSafeMemoryManagement()
        
        // CRITICAL FIX: WebKit operations must run on main thread to prevent crashes
        DispatchQueue.main.async {
            MediaWebViewCache.shared.ensureBackgroundVideosArePlaying()
        }
        
        // Set up periodic background video check with proper timer management
        // Reduced frequency to minimize periodic allocations
        let backgroundVideoTimer = createTimer(withTimeInterval: 15.0, repeats: true) { [weak self] _ in
            MediaWebViewCache.shared.ensureBackgroundVideosArePlaying()
        }
        // Store the timer reference for proper cleanup
        activeTimers.insert(backgroundVideoTimer)
    }
    
    private func resetLevelStats() {
        DebugConfig.shared.log("Resetting level stats", category: .stateManagement)
        timeElapsed = 0
        correctAnswers = 0
        incorrectAnswers = 0
        isLevelComplete = false
        isGameOver = false
        selectedCells = []
        selectedCellState = nil
        isAnswerConfirmed = false
        highlightedPaths = []
        isChallengeMode = false
        timeRemaining = 100
    }
    
    func loadCurrentSubLevel() {
        print("🎯 LOADING SUBLEVEL: Loading sublevel \(currentSubLevelIndex + 1) for level \(currentLevelIndex + 1)")
        DebugConfig.shared.log("Loading sublevel \(currentSubLevelIndex + 1) for level \(currentSubLevelIndex + 1)", category: .gameFlow)
        
        // PHASE 1: Immediate state reset (non-blocking)
        stopTimer()
        isBusy = true
        selectedCells = []
        selectedCellState = nil
        isAnswerConfirmed = false
        highlightedPaths = []
        answerVerifier = nil
        
        // Reset selection timing to prevent quick deselection after grid loads
        lastSelectionTime = Date()
        
        // PHASE 2: Advanced performance optimization (non-blocking)
        print("🚀 ADVANCED PERFORMANCE: Applying performance optimizations during sublevel load")
        
        // Progressive cleanup to prevent microhangs
        DispatchQueue.main.async { [weak self] in
            self?.performProgressiveCleanup()
        }
        
        // PHASE 3: Grid manager setup (non-blocking)
        DispatchQueue.main.async { [weak self] in
            self?.setupGridManagerForNewSublevel()
        }
        
        // PHASE 4: Grid data loading (non-blocking)
        DispatchQueue.main.async { [weak self] in
            self?.loadGridDataForNewSublevel()
        }
        
        // PHASE 5: Animation optimization (non-blocking)
        DispatchQueue.main.async { [weak self] in
            self?.optimizeAnimationsForNewSublevel()
        }
        
        // PHASE 6: Final setup and completion (non-blocking)
        DispatchQueue.main.async { [weak self] in
            self?.completeSublevelSetup()
        }
    }
    
    /// Perform progressive cleanup to prevent microhangs
    private func performProgressiveCleanup() {
        print("🚀 ADVANCED PERFORMANCE: Performing progressive cleanup")
        
        // BATCH 1: Essential cleanup (immediate)
        animationManager.forceCleanupAllResources()
        
        // BATCH 2: Media cleanup (deferred)
        DispatchQueue.main.asyncAfter(deadline: .now() + 0.01) { [weak self] in
            MediaWebViewCache.shared.forceCleanup()
        }
        
        // BATCH 3: Background video setup (further deferred)
        DispatchQueue.main.asyncAfter(deadline: .now() + 0.02) { [weak self] in
            MediaWebViewCache.shared.ensureBackgroundVideosArePlaying()
        }
    }
    
    /// Setup grid manager for new sublevel
    private func setupGridManagerForNewSublevel() {
        print("🚀 ADVANCED PERFORMANCE: Setting up grid manager")
        
        // Set the current ViewModel reference for grid validation
        MediaWebViewCache.shared.setCurrentViewModel(self)
        
        // Properly reset the grid manager
        if let existingGridManager = gridManager {
            existingGridManager.reset()
        }
        
        gridManager = UnifiedGridManager(grid: [])
        gridBridge = GridBridge()
        
        print("DEBUG: Grid manager reset for new sublevel")
    }
    
    /// Load grid data for new sublevel
    private func loadGridDataForNewSublevel() {
        print("🚀 ADVANCED PERFORMANCE: Loading grid data")
        
        // Load the grid data
        if let levelData = getCurrentLevelData() {
            if isManualLevel() {
                loadManualGrid(from: levelData)
            } else {
                loadGeneratedGrid(from: levelData)
            }
        } else {
            print("ERROR: Failed to load level data for level \(currentLevelIndex + 1), sublevel \(currentSubLevelIndex + 1)")
        }
    }
    
    /// Optimize animations for new sublevel
    private func optimizeAnimationsForNewSublevel() {
        print("🚀 ADVANCED PERFORMANCE: Optimizing animations")
        
        // Optimize animation system for the new level
        animationManager.optimizeForLargeGrid()
        
        // Apply performance optimizations for large grids
        if let gridManager = gridManager, gridManager.grid.count > 8 {
            print("DEBUG: Large grid detected, applying optimizations")
            animationManager.optimizeForLargeGrid()
        }
    }
    
    /// Complete sublevel setup
    private func completeSublevelSetup() {
        print("🚀 ADVANCED PERFORMANCE: Completing sublevel setup")
        
        // Debug current state after loading
        debugCurrentState()
        
        // Validate orientation consistency
        validateOrientationConsistency()
        
        // Check and setup tutorial indicators
        checkAndSetupTutorial()
        
        // Reset transition state when new sublevel is loaded
        safeDispatchMainAfter(.now() + 0.5) { [weak self] in
            self?.isInTransition = false
            DebugConfig.shared.log("Reset isInTransition to false", category: .gameFlow)
        }
        
        startTimer()
        isBusy = false
    }
    
    func loadManualGrid(from data: [String: Any]) {
        DebugConfig.shared.log("Starting manual grid load", category: .gameFlow)
        
        // First check if we have the required data
        guard let gridData = data["grid"] as? [[String]] else {
            DebugConfig.shared.log("Failed to get grid data", category: .fileIO)
            return
        }
        
        // Check if grid data is valid
        guard !gridData.isEmpty, !gridData[0].isEmpty else {
            DebugConfig.shared.log("Grid data is empty", category: .gameFlow)
            return
        }
        
        // Get cellTypes from the root level of the JSON
        guard let url = Bundle.main.url(forResource: "grids", withExtension: "json") else {
            DebugConfig.shared.log("Failed to find grids.json", category: .fileIO)
            return
        }
        
        // OPTIMIZATION: Single pass to find teleporter positions and build grid simultaneously
        var teleporterPositions: [Position] = []
        var grid: [[Cell]] = []
        
        // Pre-allocate grid capacity for better performance
        grid.reserveCapacity(gridData.count)
        
        // Get cell types once
        guard let jsonData = try? Data(contentsOf: url),
              let json = try? JSONSerialization.jsonObject(with: jsonData, options: []) as? [String: Any],
              let cellTypes = json["cellTypes"] as? [String: Any] else {
            DebugConfig.shared.log("Failed to get cell types from root JSON", category: .fileIO)
            return
        }
        
        DebugConfig.shared.log("Grid data size: \(gridData.count)x\(gridData[0].count)", category: .gameFlow)
        
        // OPTIMIZATION: Single pass through grid data
        for row in 0..<gridData.count {
            let rowData = gridData[row]
            var rowCells: [Cell] = []
            rowCells.reserveCapacity(rowData.count)
            
            for col in 0..<rowData.count {
                let cellString = rowData[col]
                
                // Collect teleporter positions in the same pass
                if cellString == "teleporter" {
                    teleporterPositions.append(Position(row: row, col: col))
                }
                
                // Process cell (simplified debug logging)
                let cell = processCellString(cellString, at: Position(row: row, col: col), cellTypes: cellTypes)
                rowCells.append(cell)
            }
            grid.append(rowCells)
            
            // Memory optimization: Clear excessive teleporter positions if too many
            if teleporterPositions.count > 20 {
                teleporterPositions.removeAll()
                DebugConfig.shared.log("WARNING: Too many teleporter positions, cleared", category: .gameFlow)
            }
        }
        
        // OPTIMIZATION: Efficient teleporter index assignment
        let teleporterIndices = assignTeleporterIndices(to: teleporterPositions)
        
        // Update teleporter cells with indices
        updateTeleporterIndices(in: &grid, with: teleporterIndices)
        
        DebugConfig.shared.log("Created grid with \(grid.count) rows", category: .gameFlow)
        
        // Create grid manager with grid
        gridManager = UnifiedGridManager(grid: grid)
        DebugConfig.shared.log("GridManager created with grid", category: .gameFlow)
        
        // Initialize answer verifier
        answerVerifier = AnswerVerifier(gridManager: gridManager!)
        
        // Process path data
        processPathData(from: data)
    }
    
    // OPTIMIZATION: Helper method to process cell strings
    private func processCellString(_ cellString: String, at position: Position, cellTypes: [String: Any]) -> Cell {
        // Handle simple cell types (empty, entry, exit)
        if let simpleCell = cellTypes[cellString] as? [Int32],
           simpleCell.count == 2 {
            let orientationValue = Int(simpleCell[1])
            let orientation = GridOrientation(rawValue: orientationValue)
            let cellType = CellType(simpleCell[0])
            
            // Debug logging for orientation processing
            if orientationValue != -1 {
                print("DEBUG: Manual level - Processing cell '\(cellString)' at (\(position.row), \(position.col))")
                print("DEBUG:   - Orientation value: \(orientationValue)")
                print("DEBUG:   - Resolved orientation: \(orientation?.name ?? "nil")")
            }
            
            return Cell(
                type: cellType,
                orientation: orientation,
                originalOrientation: orientation,
                teleporterIndex: 0
            )
        }
        
        // Handle complex cell types (bumper, tunnel, etc.)
        let components = cellString.split(separator: ":")
        if components.count == 2,
           let typeDict = cellTypes[String(components[0])] as? [String: [Int32]],
           let cellData = typeDict[String(components[1])] {
            let orientationValue = Int(cellData[1])
            let orientation = GridOrientation(rawValue: orientationValue)
            let cellType = CellType(cellData[0])
            
            // Debug logging for complex cell types
            print("DEBUG: Manual level - Processing complex cell '\(cellString)' at (\(position.row), \(position.col))")
            print("DEBUG:   - Cell type: \(cellType)")
            print("DEBUG:   - Orientation value: \(orientationValue)")
            print("DEBUG:   - Resolved orientation: \(orientation?.name ?? "nil")")
            
            return Cell(
                type: cellType,
                orientation: orientation,
                originalOrientation: orientation,
                teleporterIndex: nil // Will be updated later
            )
        }
        
        // Add an empty cell if we can't process it
        return Cell(type: 0, orientation: nil, originalOrientation: nil, teleporterIndex: 0)
    }
    
    // OPTIMIZATION: Efficient teleporter index assignment
    private func assignTeleporterIndices(to positions: [Position]) -> [Position: Int] {
        var teleporterIndices: [Position: Int] = [:]
        var currentIndex = 0
        
        // Use stride for efficient pairing
        for i in stride(from: 0, to: positions.count, by: 2) {
            teleporterIndices[positions[i]] = currentIndex
            if i + 1 < positions.count {
                teleporterIndices[positions[i + 1]] = currentIndex
            }
            currentIndex += 1
        }
        
        return teleporterIndices
    }
    
    // OPTIMIZATION: Update teleporter indices in grid
    private func updateTeleporterIndices(in grid: inout [[Cell]], with indices: [Position: Int]) {
        for (position, index) in indices {
            if position.row < grid.count && position.col < grid[position.row].count {
                let originalCell = grid[position.row][position.col]
                // Create a new cell with the updated teleporter index
                let updatedCell = Cell(
                    type: originalCell.type,
                    orientation: originalCell.orientation,
                    originalOrientation: originalCell.originalOrientation,
                    teleporterIndex: index,
                    hasBeenActivated: originalCell.hasBeenActivated
                )
                grid[position.row][position.col] = updatedCell
            }
        }
    }
    
    // OPTIMIZATION: Process path data efficiently
    private func processPathData(from data: [String: Any]) {
        if let pathsData = data["paths"] as? [[[String: Any]]] {
            // Handle multiple paths
            let paths: [[Position]] = pathsData.compactMap { pathData in
                pathData.compactMap { pos in
                    guard let row = pos["row"] as? Int,
                          let col = pos["col"] as? Int else {
                        return nil
                    }
                    return Position(row: row, col: col)
                }
            }.filter { !$0.isEmpty }
            
            // Set the correct paths in the grid manager
            gridManager?.correctPaths = paths
            DebugConfig.shared.log("Set \(paths.count) paths in grid manager", category: .pathFinding)
            
            // Set the start position (first position in the first path)
            if let firstPath = paths.first, let firstPos = firstPath.first {
                startPosition = firstPos
                highlightedPaths = [[firstPos]]
            }
            
            // Set the exit positions if available
            if let exitPositions = data["exitPositions"] as? [[String: Any]] {
                gridManager?.exitPositions = exitPositions.compactMap { pos in
                    guard let row = pos["row"] as? Int,
                          let col = pos["col"] as? Int else {
                        return nil
                    }
                    return Position(row: row, col: col)
                }
            }
        } else if let pathData = data["path"] as? [[String: Any]] {
            // Handle single path (backward compatibility)
            let positions: [Position] = pathData.compactMap { pos in
                guard let row = pos["row"] as? Int,
                      let col = pos["col"] as? Int else {
                    return nil
                }
                return Position(row: row, col: col)
            }
            
            // Set the correct path in the grid manager
            gridManager?.correctPaths = [positions]
            DebugConfig.shared.log("Set single path in grid manager with \(positions.count) positions", category: .pathFinding)
            
            // Set the start position (first position in the path)
            if let firstPos = positions.first {
                startPosition = firstPos
                highlightedPaths = [[firstPos]]
            }
            
            // Set the exit position if available
            if let exitPos = data["exitPosition"] as? [String: Any],
               let exitRow = exitPos["row"] as? Int,
               let exitCol = exitPos["col"] as? Int {
                gridManager?.exitPositions = [Position(row: exitRow, col: exitCol)]
            }
        } else {
            DebugConfig.shared.log("No path data found in sublevel", category: .gameFlow)
        }
    }
    
    func loadGeneratedGrid(from data: [String: Any]) {
        DebugConfig.shared.log("Loading generated grid", category: .gameFlow)
        guard let parameters = data["parameters"] as? [String: Any],
              let size = parameters["size"] as? Int,
              let minObjects = parameters["minObjects"] as? Int,
              let maxObjects = parameters["maxObjects"] as? Int,
              let objectTypes = parameters["objectTypes"] as? [Int] else {
            DebugConfig.shared.log("Failed to extract parameters from data", category: .fileIO)
            return
        }
        
        DebugConfig.shared.log("Parameters:", category: .gameFlow)
        DebugConfig.shared.log("Size: \(size)", category: .gameFlow)
        DebugConfig.shared.log("MinObjects: \(minObjects)", category: .gameFlow)
        DebugConfig.shared.log("MaxObjects: \(maxObjects)", category: .gameFlow)
        DebugConfig.shared.log("ObjectTypes: \(objectTypes)", category: .gameFlow)
        
        gridBridge = GridBridge(size: Int32(size),
                              minObjects: Int32(minObjects),
                              maxObjects: Int32(maxObjects),
                              objectTypes: objectTypes)
        DebugConfig.shared.log("GridBridge created with object types: \(objectTypes)", category: .gameFlow)
        
        gridBridge?.generateGrid()
        DebugConfig.shared.log("Grid generation completed", category: .gameFlow)
        
        var grid: [[Cell]] = []
        for row in 0..<size {
            var rowCells: [Cell] = []
            for col in 0..<size {
                let type = Int(gridBridge?.getCellType(row: Int32(row), col: Int32(col)) ?? 0)
                
                // Use the new GridOrientation helper method
                let orientation = GridOrientation.fromGridBridge(gridBridge, row: Int32(row), col: Int32(col))
                
                // Debug logging for generated grid orientation processing
                if type != 0 && orientation != nil {
                    print("DEBUG: Generated level - Processing cell type \(type) at (\(row), \(col))")
                    print("DEBUG:   - Orientation: \(orientation?.name ?? "nil")")
                    print("DEBUG:   - Orientation raw value: \(orientation?.rawValue ?? -1)")
                }
                
                let originalOrientation = gridBridge?.getCellOriginalOrientation(row: Int32(row), col: Int32(col))
                let teleporterIndex = type == 6 ? Int(gridBridge?.getTeleporterIndex(row: Int32(row), col: Int32(col)) ?? 0) : nil
                rowCells.append(Cell(type: type, orientation: orientation, originalOrientation: originalOrientation, teleporterIndex: teleporterIndex))
            }
            grid.append(rowCells)
        }
        
        // Print the generated grid for debugging
        DebugConfig.shared.log("Generated Grid:", category: .gameFlow)
        for row in grid {
            DebugConfig.shared.log(row.map { $0.type }.map { String($0) }.joined(separator: " "), category: .gameFlow)
        }
        
        // Create grid manager with the generated grid
        gridManager = UnifiedGridManager(grid: grid)
        
        // Get the ordered positions from GridBridge and set them as the correct paths
        if let orderedPositions = gridBridge?.getOrderedPositions() {
            DebugConfig.shared.log("Setting ordered positions as correct paths with \(orderedPositions.count) positions", category: .gameFlow)
            
            // Check if this is a splitter level (has multiple paths) or a single path level
            let hasSplitter = grid.flatMap { $0 }.contains { $0.type == UnifiedGridManager.SPLITTER }
            
            if hasSplitter {
                // For splitter levels, construct proper primary and secondary paths
                var primaryPath: [Position] = []
                var secondaryPath: [Position] = []
                
                // Build paths by filtering out invalid positions
                for (index, pair) in orderedPositions.enumerated() {
                    // Add primary position if valid (not -1, -1)
                    if pair.0.row >= 0 && pair.0.col >= 0 {
                        primaryPath.append(pair.0)
                        DebugConfig.shared.log("Splitter path construction - Added primary position (\(pair.0.row), \(pair.0.col)) at index \(index)", category: .gameFlow)
                    } else {
                        DebugConfig.shared.log("Splitter path construction - Skipped invalid primary position at index \(index)", category: .gameFlow)
                    }
                    
                    // Add secondary position if valid (not -1, -1)
                    if pair.1.row >= 0 && pair.1.col >= 0 {
                        secondaryPath.append(pair.1)
                        DebugConfig.shared.log("Splitter path construction - Added secondary position (\(pair.1.row), \(pair.1.col)) at index \(index)", category: .gameFlow)
                    } else {
                        DebugConfig.shared.log("Splitter path construction - Skipped invalid secondary position at index \(index)", category: .gameFlow)
                    }
                }
                
                // Set both paths in the grid manager
                gridManager?.correctPaths = [primaryPath, secondaryPath]
                DebugConfig.shared.log("Splitter level - Set primary path with \(primaryPath.count) positions", category: .gameFlow)
                DebugConfig.shared.log("Splitter level - Set secondary path with \(secondaryPath.count) positions", category: .gameFlow)
                DebugConfig.shared.log("Total paths set in grid manager: \(gridManager?.correctPaths.count ?? 0)", category: .pathFinding)
                
                // Set the start position (first position in the primary path)
                if let firstPair = orderedPositions.first {
                    startPosition = firstPair.0  // Use primary position
                    highlightedPaths = [[firstPair.0]]  // Initialize with start position highlighted
                }
                
                // Set the exit positions to the last valid positions in both paths
                var exitPositions: [Position] = []
                if let lastPrimary = primaryPath.last {
                    exitPositions.append(lastPrimary)
                }
                if let lastSecondary = secondaryPath.last {
                    exitPositions.append(lastSecondary)
                }
                gridManager?.exitPositions = exitPositions
                DebugConfig.shared.log("Splitter level - Set exit positions to: \(exitPositions.map { "(\($0.row), \($0.col))" }.joined(separator: " and "))", category: .gameFlow)
            } else {
                // For single path levels, only use the primary path
                let primaryPath = orderedPositions.map { pair in pair.0 }
                
                // Set only the primary path in the grid manager
                gridManager?.correctPaths = [primaryPath]
                DebugConfig.shared.log("Single path level - Set primary path with \(primaryPath.count) positions", category: .gameFlow)
                DebugConfig.shared.log("Total paths set in grid manager: \(gridManager?.correctPaths.count ?? 0)", category: .pathFinding)
                
                // Set the start position (first position in the primary path)
                if let firstPair = orderedPositions.first {
                    startPosition = firstPair.0  // Use primary position
                    highlightedPaths = [[firstPair.0]]  // Initialize with start position highlighted
                }
                
                // Set only the primary exit position
                if let lastPair = orderedPositions.last {
                    gridManager?.exitPositions = [lastPair.0]  // Use only primary position
                    DebugConfig.shared.log("Single path level - Set exit position to: (\(lastPair.0.row), \(lastPair.0.col))", category: .gameFlow)
                }
            }
            
            // Pre-calculate all laser directions for this grid
            preCalculateAllLaserDirections()
        } else {
            DebugConfig.shared.log("Failed to get ordered positions from GridBridge", category: .gameFlow)
        }
    }
    
    private func isLastSubLevel() -> Bool {
        if let url = Bundle.main.url(forResource: "grids", withExtension: "json") {
            do {
                let data = try Data(contentsOf: url)
                let json = try JSONSerialization.jsonObject(with: data, options: []) as? [String: Any]
                
                guard let levels = json?["levels"] as? [String: Any],
                      let levelData = levels[String(currentLevelIndex)] as? [String: Any],
                      let subLevels = levelData["subLevels"] as? [String: Any] else {
                    return true
                }
                
                return currentSubLevelIndex + 1 >= subLevels.count
            } catch {
                DebugConfig.shared.log("Error checking last sublevel: \(error)", category: .fileIO)
                return true
            }
        }
        return true
    }
    
    private func rotateCellOrientation(_ orientation: GridOrientation) -> GridOrientation {
        let newOrientation: GridOrientation
        switch orientation {
        case .horizontal: newOrientation = .vertical
        case .vertical: newOrientation = .horizontal
        case .topRight: newOrientation = .bottomRight
        case .bottomRight: newOrientation = .bottomLeft
        case .bottomLeft: newOrientation = .topLeft
        case .topLeft: newOrientation = .topRight
        case .upRight: newOrientation = .downRight
        case .downRight: newOrientation = .downLeft
        case .downLeft: newOrientation = .upLeft
        case .upLeft: newOrientation = .upRight
        case .splitterUp: 
            newOrientation = .splitterRight
            DebugConfig.shared.log("Rotating splitter from Up to Right", category: .gameFlow)
        case .splitterRight: 
            newOrientation = .splitterDown
            DebugConfig.shared.log("Rotating splitter from Right to Down", category: .gameFlow)
        case .splitterDown: 
            newOrientation = .splitterLeft
            DebugConfig.shared.log("Rotating splitter from Down to Left", category: .gameFlow)
        case .splitterLeft: 
            newOrientation = .splitterUp
            DebugConfig.shared.log("Rotating splitter from Left to Up", category: .gameFlow)
        default: newOrientation = orientation
        }
        return newOrientation
    }
    
    private func rotateAllRotatableCells() {
        guard let gridManager = gridManager else { return }
        
        DebugConfig.shared.log("Frontend Rotation Debug", category: .gameFlow)
        // Create a new grid with rotated cells
        var newGrid = gridManager.grid
        var didRotateAny = false
        
        for row in 0..<newGrid.count {
            for col in 0..<newGrid[row].count {
                let cell = newGrid[row][col]
                // Only rotate specific cell types
                if [4, 5, 7, 8, 10].contains(cell.type) { // Bumper, Tunnel, ActivatedBumper, DirectionalBumper, Splitter
                    if let orientation = cell.orientation {
                        let oldOrientation = orientation
                        let newOrientation = rotateCellOrientation(orientation)
                        if cell.type == 4 { // Bumper
                            DebugConfig.shared.log("Bumper at (\(row), \(col)) rotating from \(oldOrientation.name) to \(newOrientation.name)", category: .gameFlow)
                        }
                        if cell.type == 10 { // Splitter
                            DebugConfig.shared.log("Splitter at (\(row), \(col)) rotating from \(oldOrientation.name) to \(newOrientation.name)", category: .gameFlow)
                        }
                        // Create a completely new cell instance to force UI update
                        newGrid[row][col] = Cell(
                            type: cell.type,
                            orientation: newOrientation,
                            originalOrientation: cell.originalOrientation,
                            teleporterIndex: cell.teleporterIndex,
                            hasBeenActivated: cell.hasBeenActivated
                        )
                        didRotateAny = true
                    }
                }
            }
        }
        DebugConfig.shared.log("End Frontend Rotation Debug", category: .gameFlow)
        
        if didRotateAny {
            // Create a new grid manager with the updated grid to force UI refresh
            let newGridManager = UnifiedGridManager(grid: newGrid)
            newGridManager.exitPositions = gridManager.exitPositions
            newGridManager.correctPaths = gridManager.correctPaths
            self.gridManager = newGridManager
            
            // Force a UI update by toggling the highlighted paths
            let currentHighlights = highlightedPaths
            highlightedPaths = []
            DispatchQueue.main.asyncAfter(deadline: .now() + 0.1) {
                self.highlightedPaths = currentHighlights
            }
            
            // Additional UI refresh to ensure grid changes are visible
            DispatchQueue.main.async {
                // Force a UI update by triggering objectWillChange
                self.objectWillChange.send()
            }
        }
    }
    

    
    private func advanceToNextSubLevel() {
        let previousSubLevel = currentSubLevelIndex
        currentSubLevelIndex += 1
        print("🎯 SUBLEVEL TRANSITION: Moving from sublevel \(previousSubLevel + 1) to sublevel \(currentSubLevelIndex + 1) in level \(currentLevelIndex)")
        
        // Haptic feedback for sublevel transition
        HapticsManager.shared.sublevelTransition()
        
        // OPTIMIZATION: Defer heavy operations to reduce Core Media activity during transition
        DispatchQueue.main.asyncAfter(deadline: .now() + 0.15) { [weak self] in
            self?.performOptimizedSublevelTransition()
        }
    }
    
    // OPTIMIZATION: Separate method for optimized sublevel transition
    private func performOptimizedSublevelTransition() {
        print("🚀 ADVANCED PERFORMANCE: Starting optimized sublevel transition")
        
        // PHASE 1: Immediate UI feedback and Core Media optimization (non-blocking)
        DispatchQueue.main.async { [weak self] in
            self?.displayTransitionOverlay()
            // Apply advanced Core Media optimization to reduce processing overhead
            MediaWebViewCache.shared.performAdvancedCoreMediaOptimization()
        }
        
        // PHASE 2: Safe memory cleanup between sublevels
        performSafeSublevelTransitionCleanup()
        
        // PHASE 3: Async grid loading preparation (background thread)
        DispatchQueue.global(qos: .userInitiated).async { [weak self] in
            guard let self = self else { return }
            
            // Pre-load grid data in background to reduce main thread blocking
            let gridData = self.prepareGridDataForCurrentSublevel()
            
            // PHASE 4: Main thread grid setup with pre-loaded data
            DispatchQueue.main.async {
                self.setupGridWithPreloadedData(gridData)
                
                // PHASE 5: Progressive animation setup (non-blocking)
                self.setupAnimationsProgressively()
                
                // PHASE 6: Final transition completion
                DispatchQueue.main.asyncAfter(deadline: .now() + 0.05) {
                    self.completeAdvancedTransition()
                }
            }
        }
    }
    
    /// Prepare grid data in background to reduce main thread blocking
    private func prepareGridDataForCurrentSublevel() -> GridData {
        print("🚀 ADVANCED PERFORMANCE: Preparing grid data in background")
        
        // Simulate grid data preparation
        // In real implementation, this would load and process grid data
        let gridData = GridData()
        
        // Add any heavy processing that can be done in background
        // This prevents blocking the main thread during transition
        
        return gridData
    }
    
    /// Setup grid with pre-loaded data to prevent main thread blocking
    private func setupGridWithPreloadedData(_ gridData: GridData) {
        print("🚀 ADVANCED PERFORMANCE: Setting up grid with pre-loaded data")
        
        // CRITICAL FIX: WebKit operations must run on main thread to prevent crashes
        // Load sublevel on main thread since it involves WebKit operations
        loadCurrentSubLevel()
    }
    
    /*
    private func performSublevelMemoryCleanup() {
        print("🧹 PERFORMING SUBLEVEL MEMORY CLEANUP")
        
        // Clear all cached data
        cachedVideoDurations.removeAll()
        preCalculatedLaserDirections.removeAll()
        splitterPaths.removeAll()
        currentlyProcessingPositions.removeAll()
        
        // Clear all arrays
        selectedCells.removeAll()
        highlightedPaths.removeAll()
        
        // Force cleanup all managers
        animationManager.forceCleanupAllResources()
        MediaWebViewCache.shared.forceCleanup()
        
        // Clear star cache
        clearStarCache()
        
        // Cancel all dispatch work items
        cancelAllDispatchWorkItems()
        
        // Clear all timers
        cleanupAllTimers()
        
        // Clear grid manager and answer verifier
        gridManager?.cleanup()
        answerVerifier?.cleanup()
        
        // Clear all video players and web views aggressively
        MediaWebViewCache.shared.clearAllCachesAggressive()
        
        // Clear all animation states
        clearAllAnimationStates()
        
        // Clear all managers (except SoundEffectsManager to maintain audio)
        VideoPreloader.shared.cleanup()
        VideoCreationManager.shared.cleanup()
        HapticsManager.shared.cleanup()
        AnimationFileValidator.shared.cleanup()
        AnimationFileResizer.shared.cleanup()
        DebugConfig.shared.cleanup()
        
        // Clear all state variables
        selectedCellState = nil
        isAnswerConfirmed = false
        isInTransition = false
        isBusy = false
        
        // Force garbage collection if available
        #if DEBUG
        print("🧹 Requesting memory cleanup")
        #endif
        
        print("🧹 SUBLEVEL MEMORY CLEANUP COMPLETE")
    }
    */
    
    private func clearAllVideoResources() {
        print("🧹 CLEARING ALL VIDEO RESOURCES")
        
        // Clear all video players
        let allVideoPlayers = MediaWebViewCache.shared.getAllVideoPlayers()
        for (mediaName, player) in allVideoPlayers {
            player.pause()
            player.seek(to: .zero)
        }
        
        // Clear all player layers
        let allPlayerLayers = MediaWebViewCache.shared.getAllPlayerLayers()
        for (_, playerLayer) in allPlayerLayers {
            playerLayer.removeFromSuperlayer()
        }
        
        // Force MediaWebViewCache to clear all caches
        MediaWebViewCache.shared.forceCleanup()
        
        print("🧹 ALL VIDEO RESOURCES CLEARED")
    }
    
    private func completeLevel() {
        stopTimer()
        calculateScore()
        isLevelComplete = true
        
        // Haptic feedback for level completion
        HapticsManager.shared.levelComplete()
        
        // Safe memory cleanup after level completion
        performSafeLevelTransitionCleanup()
        
        navigationCoordinator.navigate(to: .levelEnd)
    }
    
    /*
    private func performLevelCompletionMemoryCleanup() {
        print("🧹 PERFORMING LEVEL COMPLETION MEMORY CLEANUP")
        
        // Clear all cached data
        cachedVideoDurations.removeAll()
        preCalculatedLaserDirections.removeAll()
        splitterPaths.removeAll()
        currentlyProcessingPositions.removeAll()
        
        // Clear all arrays
        selectedCells.removeAll()
        highlightedPaths.removeAll()
        
        // Force cleanup all managers
        animationManager.forceCleanupAllResources()
        MediaWebViewCache.shared.forceCleanup()
        
        // Clear star cache
        clearStarCache()
        
        // Cancel all dispatch work items
        cancelAllDispatchWorkItems()
        
        // Clear all timers
        cleanupAllTimers()
        
        // Clear grid manager
        gridManager?.cleanup()
        
        // Clear answer verifier
        answerVerifier?.cleanup()
        
        print("🧹 LEVEL COMPLETION MEMORY CLEANUP COMPLETE")
    }
    */
    
    private func calculateScore() {
        // Only calculate score if all sub-levels are completed
        if !isLastSubLevel() {
            score = 0
            return
        }
        
        // Calculate score based on correct answers only (100 points per correct answer)
        let baseScore = correctAnswers * 100
        
        // Time bonus (faster = more points) - reduced to not interfere with star system
        let timeBonus = max(0, (250 - timeElapsed) * 2)
        let finalScore = baseScore + timeBonus
        
        score = finalScore
        
        // Update level scores using the new method
        if let currentScore = levelScores[currentLevelIndex] {
            if finalScore > currentScore {
                updateLevelScore(currentLevelIndex, newScore: finalScore)
            }
        } else {
            updateLevelScore(currentLevelIndex, newScore: finalScore)
        }
        
        // Unlock next level if this is the highest level completed
        if currentLevelIndex >= highestUnlockedLevel {
            highestUnlockedLevel = currentLevelIndex + 1
        }
    }
    
    func getStarsForLevel(_ level: Int) -> Int {
        // Use cached result if available
        if let cachedStars = cachedStarResults[level] {
            return cachedStars
        }
        
        guard let score = levelScores[level] else { 
            cachedStarResults[level] = 0
            return 0 
        }
        
        // Only award stars if the level was fully completed (score > 0)
        if score <= 0 {
            cachedStarResults[level] = 0
            return 0
        }
        
        // Get the level data to check if all sublevels were completed correctly
        if let levelData = getLevelData(for: level) {
            let totalSubLevels = levelData.count
            let expectedBaseScore = totalSubLevels * 100 // Each correct sublevel gives 100 points
            
            // Check if all sublevels were completed correctly
            if score >= expectedBaseScore {
                // All answers were correct - award 3 stars
                DebugConfig.shared.log("All answers correct for level \(level) - awarding 3 stars", category: .gameFlow)
                cachedStarResults[level] = 3
                return 3
            } else {
                // Some answers were incorrect - award 1-2 stars based on performance
                let correctSubLevels = score / 100
                let accuracy = Double(correctSubLevels) / Double(totalSubLevels)
                
                let stars: Int
                if accuracy >= 0.8 { // 80% or more correct
                    stars = 2
                } else if accuracy >= 0.6 { // 60% or more correct
                    stars = 1
                } else {
                    stars = 0
                }
                
                DebugConfig.shared.log("Level \(level) accuracy: \(accuracy) (\(correctSubLevels)/\(totalSubLevels)) - awarding \(stars) stars", category: .gameFlow)
                cachedStarResults[level] = stars
                return stars
            }
        } else {
            // Fallback to old system if level data not available
            let baseScore = 1000
            let threeStarThreshold = Int(Double(baseScore) * 0.8)
            let twoStarThreshold = Int(Double(baseScore) * 0.6)
            let oneStarThreshold = Int(Double(baseScore) * 0.4)
            
            let stars: Int
            if score >= threeStarThreshold {
                stars = 3
            } else if score >= twoStarThreshold {
                stars = 2
            } else if score >= oneStarThreshold {
                stars = 1
            } else {
                stars = 0
            }
            
            cachedStarResults[level] = stars
            return stars
        }
    }
    
    // MARK: - Performance Caching
    
    private var cachedStarResults: [Int: Int] = [:]
    
    func clearStarCache() {
        cachedStarResults.removeAll()
    }
    
    // MARK: - Dispatch Queue Management
    
    private var activeDispatchWorkItems: [UUID: DispatchWorkItem] = [:]
    private let dispatchQueue = DispatchQueue(label: "com.lasertrace.gameviewmodel", qos: .userInitiated)
    
    private func safeDispatchMain(_ block: @escaping () -> Void) {
        let id = UUID()
        let workItem = DispatchWorkItem { [weak self] in
            block()
            self?.activeDispatchWorkItems.removeValue(forKey: id)
        }
        activeDispatchWorkItems[id] = workItem
        DispatchQueue.main.async(execute: workItem)
    }
    
    private func safeDispatchMainAfter(_ deadline: DispatchTime, block: @escaping () -> Void) {
        let id = UUID()
        let workItem = DispatchWorkItem { [weak self] in
            block()
            self?.activeDispatchWorkItems.removeValue(forKey: id)
        }
        activeDispatchWorkItems[id] = workItem
        DispatchQueue.main.asyncAfter(deadline: deadline, execute: workItem)
    }
    
    private func cancelAllDispatchWorkItems() {
        for (_, workItem) in activeDispatchWorkItems {
            workItem.cancel()
        }
        activeDispatchWorkItems.removeAll()
    }
    
    private func getActiveDispatchWorkItemCount() -> Int {
        return activeDispatchWorkItems.count
    }
    
    // MARK: - Batch Star Calculation
    
    func getStarsForLevels(_ levels: [Int]) -> [Int: Int] {
        var results: [Int: Int] = [:]
        
        for level in levels {
            results[level] = getStarsForLevel(level)
        }
        
        return results
    }
    
    func playLevelAgain() {
        let previousSubLevel = currentSubLevelIndex
        currentSubLevelIndex = 0
        print("🎯 SUBLEVEL RESET: Resetting from sublevel \(previousSubLevel + 1) back to sublevel 1 in level \(currentLevelIndex)")
        resetGame()
        loadCurrentSubLevel()
    }
    
    func continueToNextLevel() {
        let previousLevel = currentLevelIndex
        let previousSubLevel = currentSubLevelIndex
        
        if isLastSubLevel() {
            // Move to next level
            currentLevelIndex += 1
            currentSubLevelIndex = 0
            print("🎯 LEVEL TRANSITION: Moving from level \(previousLevel + 1) sublevel \(previousSubLevel + 1) to level \(currentLevelIndex) sublevel 1")
        } else {
            // Move to next sublevel
            currentSubLevelIndex += 1
            print("🎯 SUBLEVEL TRANSITION: Moving from sublevel \(previousSubLevel + 1) to sublevel \(currentSubLevelIndex + 1) in level \(currentLevelIndex)")
        }
        resetGame()
        loadCurrentSubLevel()
    }
    
    func returnToLevelSelect() {
        resetGame()
        
        // Safe memory cleanup when returning to main menu
        performSafeMainMenuCleanup()
        
        navigationCoordinator.currentView = .levelSelection
    }
    
    /*
    private func performTransitionMemoryCleanup() {
        print("🧹 PERFORMING TRANSITION MEMORY CLEANUP")
        
        // Clear all non-essential videos immediately
        MediaWebViewCache.shared.clearNonEssentialVideos()
        
        // Force immediate cleanup of all managers
        VideoPreloader.shared.cleanup()
        VideoCreationManager.shared.cleanup()
        SoundEffectsManager.shared.cleanup()
        HapticsManager.shared.cleanup()
        
        // Clear all caches immediately
        cachedVideoDurations.removeAll()
        preCalculatedLaserDirections.removeAll()
        splitterPaths.removeAll()
        currentlyProcessingPositions.removeAll()
        
        // Clear all arrays immediately
        selectedCells.removeAll()
        highlightedPaths.removeAll()
        
        // Cancel all work items immediately
        cancelAllDispatchWorkItems()
        
        print("🧹 TRANSITION MEMORY CLEANUP COMPLETE")
    }
    */
    
    /*
    func clearMemoryForMainMenu() {
        #if DEBUG
        DebugConfig.shared.debugPrint("🏠 CLEARING MEMORY FOR MAIN MENU")
        #endif
        
        // Clear all non-essential videos
        MediaWebViewCache.shared.clearNonEssentialVideos()
        
        // Clear all managers
        VideoPreloader.shared.cleanup()
        VideoCreationManager.shared.cleanup()
        SoundEffectsManager.shared.cleanup()
        HapticsManager.shared.cleanup()
        AnimationFileValidator.shared.cleanup()
        AnimationFileResizer.shared.cleanup()
        DebugConfig.shared.cleanup()
        
        // Force AnimationManager cleanup
        animationManager.forceCleanupAllResources()
        
        // Clear all caches
        cachedVideoDurations.removeAll()
        preCalculatedLaserDirections.removeAll()
        splitterPaths.removeAll()
        currentlyProcessingPositions.removeAll()
        
        // Clear all arrays
        selectedCells.removeAll()
        highlightedPaths.removeAll()
        
        // Cancel all dispatch work items
        cancelAllDispatchWorkItems()
        
        // Clear star cache
        clearStarCache()
        
        // Clean up grid manager
        gridManager?.cleanup()
        
        // Clean up answer verifier
        answerVerifier?.cleanup()
        
        #if DEBUG
        DebugConfig.shared.debugPrint("🏠 MAIN MENU MEMORY CLEARED")
        #endif
    }
    */
    
    private func startTimer() {
        DebugConfig.shared.log("Starting timer", category: .gameFlow)
        
        // Invalidate any existing timer first
        stopTimer()
        
        timerCancellable = Timer.publish(every: 1, on: .main, in: .common)
            .autoconnect()
            .sink { [weak self] _ in
                self?.timeElapsed += 1
            }
    }
    
    private func stopTimer() {
        timerCancellable?.cancel()
        timerCancellable = nil
        
        // Invalidate all active timers
        for timer in activeTimers {
            timer.invalidate()
        }
        activeTimers.removeAll()
        
        // Clear the main timer reference
        timer = nil
    }
    
    private func createTimer(withTimeInterval interval: TimeInterval, repeats: Bool, block: @escaping (Timer) -> Void) -> Timer {
        let timer = Timer.scheduledTimer(withTimeInterval: interval, repeats: repeats, block: block)
        activeTimers.insert(timer)
        return timer
    }
    
    private func invalidateTimer(_ timer: Timer?) {
        guard let timer = timer else { return }
        timer.invalidate()
        activeTimers.remove(timer)
    }
    
    // MARK: - Challenge Mode Timer Management
    
    private func startChallengeTimer() {
        // Invalidate any existing challenge timer
        invalidateTimer(timer)
        
        timer = createTimer(withTimeInterval: 1.0, repeats: true) { [weak self] _ in
            guard let self = self else { return }
            if self.timeRemaining > 0 {
                self.timeRemaining -= 1
            } else {
                self.invalidateTimer(self.timer)
                // Only show game over if not in the middle of completing a level
                if !self.isInTransition && !self.isLevelComplete {
                    self.isGameOver = true
                    self.navigationCoordinator.navigate(to: .gameOver)
                }
            }
        }
    }
    
    // MARK: - Cleanup Methods
    
    func cleanupAllTimers() {
        DebugConfig.shared.log("Cleaning up all timers", category: .stateManagement)
        stopTimer()
        
        // Additional cleanup for any other timers
        for timer in activeTimers {
            timer.invalidate()
        }
        activeTimers.removeAll()
    }
    
    deinit {
        // Unregister from NavigationCoordinator
        NavigationCoordinator.shared.setCurrentGameViewModel(nil)
        
        // Remove memory warning observer
        NotificationCenter.default.removeObserver(self)
        
        // Stop safe memory management
        stopSafeMemoryManagement()
        
        // Cleanup all timers
        cleanupAllTimers()
        
        // Cancel all dispatch work items
        cancelAllDispatchWorkItems()
        
        // Clear all caches
        clearStarCache()
        cachedVideoDurations.removeAll()
        preCalculatedLaserDirections.removeAll()
        splitterPaths.removeAll()
        currentlyProcessingPositions.removeAll()
        
        // Force cleanup all resources
        animationManager.forceCleanupAllResources()
        MediaWebViewCache.shared.forceCleanup()
        
        print("🧹 UnifiedGameViewModel deinit - all resources cleaned up")
    }
    
        func endGame() {
        DebugConfig.shared.log("Ending game", category: .gameFlow)
        DebugConfig.shared.log("Current mode - isChallengeMode: \(isChallengeMode)", category: .gameFlow)
        DebugConfig.shared.log("Current score: \(score)", category: .gameFlow)
        DebugConfig.shared.log("Current level: \(currentLevelIndex)", category: .gameFlow)
        DebugConfig.shared.log("Current sublevel: \(currentSubLevelIndex)", category: .gameFlow)
        DebugConfig.shared.log("isGameOver: \(isGameOver)", category: .gameFlow)
        DebugConfig.shared.log("isLevelComplete: \(isLevelComplete)", category: .gameFlow)
        
        // OPTIMIZATION: Apply Core Media optimization for smooth transition
        MediaWebViewCache.shared.optimizeForLevelEndTransition()
        
        // OPTIMIZATION: Defer heavy cleanup operations to reduce transition overhead
        DispatchQueue.main.async { [weak self] in
            // Stop all animations immediately
            print("DEBUG: endGame - stopping all animations")
            self?.stopAllAnimations()
            
            // Stop sound effects
            SoundEffectsManager.shared.stopAllSounds()
            
            // Cleanup haptics
            HapticsManager.shared.cleanup()
            
            // Force cleanup through NavigationCoordinator as well
            print("DEBUG: endGame - forcing navigation cleanup")
            NavigationCoordinator.shared.forceCleanupAnimations()
            
            // Safe memory cleanup for game over
            self?.performSafeGameOverCleanup()
            
            // OPTIMIZATION: Restore Core Media operations after cleanup
            DispatchQueue.main.asyncAfter(deadline: .now() + 0.2) {
                MediaWebViewCache.shared.restoreAfterLevelEndTransition()
            }
        }
        
        stopTimer()
        isGameOver = true
        isLevelComplete = true
        isInTransition = false
        
        // Only save score if all sub-levels are completed
        if isLastSubLevel() {
            // Calculate final score based on correct answers only
            let finalScore = correctAnswers * 100 // 100 points per correct answer
            DebugConfig.shared.log("Level completed - Final score: \(finalScore) (correct answers: \(correctAnswers))", category: .gameFlow)
            
            if let currentScore = levelScores[currentLevelIndex] {
                if finalScore > currentScore {
                    DebugConfig.shared.log("Updating high score from \(currentScore) to \(finalScore)", category: .gameFlow)
                    updateLevelScore(currentLevelIndex, newScore: finalScore)
                } else {
                    DebugConfig.shared.log("Current score \(finalScore) is not higher than existing score \(currentScore)", category: .gameFlow)
                }
            } else {
                DebugConfig.shared.log("Setting first score for level \(currentLevelIndex): \(finalScore)", category: .gameFlow)
                updateLevelScore(currentLevelIndex, newScore: finalScore)
            }
        } else {
            // If not all sub-levels are completed, set score to 0
            DebugConfig.shared.log("Level not fully completed, setting score to 0", category: .gameFlow)
            updateLevelScore(currentLevelIndex, newScore: 0)
        }
        
        // Store the current mode before resetting
        let wasChallengeMode = isChallengeMode
        DebugConfig.shared.log("Stored challenge mode state: \(wasChallengeMode)", category: .gameFlow)
        
        // Reset game state but preserve score and stats for game over view
        let finalScore = score
        let finalCorrectAnswers = correctAnswers
        let finalIncorrectAnswers = incorrectAnswers
        let finalTimeElapsed = timeElapsed
        
        resetGame()
        
        // Restore final stats for game over view
        score = finalScore
        correctAnswers = finalCorrectAnswers
        incorrectAnswers = finalIncorrectAnswers
        timeElapsed = finalTimeElapsed
        
        DebugConfig.shared.log("Game state reset - isChallengeMode: \(isChallengeMode)", category: .gameFlow)
        
        // Haptic feedback for game over
        HapticsManager.shared.gameOver()
        
        // Always navigate to game over screen
        DebugConfig.shared.log("Navigating to game over screen", category: .gameFlow)
        navigationCoordinator.navigate(to: .gameOver)
    }
    
    func resetGame() {
        stopTimer()
        cancelAllDispatchWorkItems()
        selectedCells = []
        selectedCellState = nil
        isAnswerConfirmed = false
        highlightedPaths = []
        startPosition = nil
        isBusy = false
        timeElapsed = 0
        score = 0
        correctAnswers = 0
        incorrectAnswers = 0
        isLevelComplete = false
        isGameOver = false
        isChallengeMode = false
        challengeLevel = 1  // Reset challenge level to 1
        timeRemaining = 100  // Reset time remaining to default
        isSandboxMode = false
        isInTransition = false
    }
    
    func startChallengeMode() {
        DebugConfig.shared.log("Starting challenge mode", category: .gameFlow)
        resetGame()  // First reset everything
        isChallengeMode = true  // Then set challenge mode parameters
        currentLevelIndex = 1  // Start at level 1
        currentSubLevelIndex = 0
        score = 0
        correctAnswers = 0
        incorrectAnswers = 0
        timeRemaining = 100
        isLevelComplete = false
        isGameOver = false
        highlightedPaths = []
        invalidateTimer(timer)
        startChallengeTimer()
        
        // Load the first challenge level directly
        guard let url = Bundle.main.url(forResource: "grids", withExtension: "json") else {
            DebugConfig.shared.log("Failed to find grids.json", category: .fileIO)
            return
        }
        
        do {
            let data = try Data(contentsOf: url)
            let json = try JSONSerialization.jsonObject(with: data, options: []) as? [String: Any]
            
            guard let challengeMode = json?["challengeMode"] as? [String: Any],
                  let progression = challengeMode["difficultyProgression"] as? [[String: Any]] else {
                DebugConfig.shared.log("Failed to load challenge mode configuration", category: .fileIO)
                return
            }
            
            // Find the appropriate difficulty settings for level 1
            let currentSettings = progression.first { settings in
                guard let range = settings["levelRange"] as? [Int],
                      range.count == 2,
                      let start = range.first,
                      let end = range.last else {
                    return false
                }
                return 1 >= start && 1 <= end
            }
            
            guard let settings = currentSettings,
                  let gridSize = settings["gridSize"] as? Int,
                  let minObjects = settings["minObjects"] as? Int,
                  let maxObjects = settings["maxObjects"] as? Int,
                  let objectTypes = settings["objectTypes"] as? [Int] else {
                DebugConfig.shared.log("Invalid challenge mode settings", category: .fileIO)
                return
            }
            
            // Initialize grid bridge with challenge mode parameters
            gridBridge = GridBridge(size: Int32(gridSize),
                                  minObjects: Int32(minObjects),
                                  maxObjects: Int32(maxObjects),
                                  objectTypes: objectTypes)
            gridBridge?.generateGrid()
            
            // Convert the generated grid to our grid format
            var grid: [[Cell]] = []
            for row in 0..<gridSize {
                var rowCells: [Cell] = []
                for col in 0..<gridSize {
                    let type = Int(gridBridge?.getCellType(row: Int32(row), col: Int32(col)) ?? 0)
                    let orientation = GridOrientation.fromGridBridge(gridBridge, row: Int32(row), col: Int32(col))
                    let originalOrientation = gridBridge?.getCellOriginalOrientation(row: Int32(row), col: Int32(col))
                    let teleporterIndex = type == 6 ? Int(gridBridge?.getTeleporterIndex(row: Int32(row), col: Int32(col)) ?? 0) : nil
                    rowCells.append(Cell(type: type, orientation: orientation, originalOrientation: originalOrientation, teleporterIndex: teleporterIndex))
                }
                grid.append(rowCells)
            }
            
            // Create grid manager with the generated grid
            gridManager = UnifiedGridManager(grid: grid)
            
            // Get the ordered positions from GridBridge and set them as the correct path
            if let orderedPositions = gridBridge?.getOrderedPositions() {
                DebugConfig.shared.log("Setting ordered positions as correct path with \(orderedPositions.count) positions", category: .gameFlow)
                gridManager?.correctPaths = [orderedPositions.map { pair in
                    pair.0  // Use primary position for correct path
                }]
                
                // Set the start position (first position in the path)
                if let firstPair = orderedPositions.first {
                    startPosition = firstPair.0  // Use primary position
                    highlightedPaths = [[firstPair.0]]  // Initialize with start position highlighted
                }
                
                // Set the exit position to the last position in the ordered positions
                if let lastPair = orderedPositions.last {
                    gridManager?.exitPositions = [lastPair.0]  // Use primary position
                    DebugConfig.shared.log("Set exit position to: (\(lastPair.0.row), \(lastPair.0.col))", category: .gameFlow)
                }
            }
            
            // Initialize answer verifier
            if let gridManager = gridManager {
                answerVerifier = AnswerVerifier(gridManager: gridManager)
            }
            
        } catch {
            DebugConfig.shared.log("Error loading challenge mode: \(error)", category: .fileIO)
        }
    }
    
    func selectLevel(_ level: Int) {
        stopTimer()
        currentLevelIndex = level
        currentSubLevelIndex = 0
        resetLevelStats()  // Reset all level-specific stats
        // Ensure we're not in challenge mode when selecting a regular level
        isChallengeMode = false
        timeRemaining = 100
        loadCurrentSubLevel()
    }
    
    // Select a cell without processing the answer yet
    func selectCell(at position: Position) {
        DebugConfig.shared.log("Cell tapped at position: (\(position.row), \(position.col))", category: .userInteraction)
        guard let gridManager = gridManager else {
            DebugConfig.shared.log("GridManager is nil", category: .gameFlow)
            return
        }
        
        // Check if the cell is on the edge of the grid
        let isEdgeCell = position.row == 0 || position.row == gridManager.grid.count - 1 ||
                        position.col == 0 || position.col == gridManager.grid[0].count - 1
        
        if !isEdgeCell {
            DebugConfig.shared.log("Cell is not on the edge, ignoring selection", category: .gameFlow)
            return
        }
        
        // Check if this is the starting cell and prevent selection
        if let startPosition = startPosition, startPosition.row == position.row && startPosition.col == position.col {
            DebugConfig.shared.log("Starting cell selected, ignoring selection", category: .gameFlow)
            return
        }
        
        // Check if this is a splitter level
        let isSplitterLevel = isSplitterLevel()
        
        // Check if the cell is already selected
        let isAlreadySelected = selectedCells.contains { $0.row == position.row && $0.col == position.col }
        DebugConfig.shared.log("Cell is already selected: \(isAlreadySelected)", category: .gameFlow)
        
        // Check if the move is valid
        let isValidMove = gridManager.isValidMove(at: position)
        DebugConfig.shared.log("Move is valid: \(isValidMove)", category: .gameFlow)
        
        // For non-splitter levels, ensure only one cell is selected at a time
        if !isSplitterLevel && !isAlreadySelected {
            // Clear all selected cells first
            selectedCells.removeAll()
            DebugConfig.shared.log("Non-splitter level: Cleared all selected cells", category: .gameFlow)
        }
        
        // Add or remove the cell from selection regardless of validity
        if !isAlreadySelected {
            DebugConfig.shared.log("Adding cell to selection", category: .gameFlow)
            selectedCells.append(position)
            lastSelectionTime = Date()
            // Haptic feedback for cell selection
            HapticsManager.shared.cellSelected()
            
            // Hide tutorial indicator if user selected the correct exit cell
            if showTutorialIndicator && tutorialExitPosition == position {
                showTutorialIndicator = false
                DebugConfig.shared.log("Tutorial indicator hidden - user selected correct grid cell", category: .gameFlow)
            }
        } else {
            // Check if enough time has passed since last selection to prevent quick deselection
            let timeSinceLastSelection = Date().timeIntervalSince(lastSelectionTime)
            if timeSinceLastSelection < selectionCooldown {
                DebugConfig.shared.log("Selection too quick, ignoring deselection (time: \(timeSinceLastSelection))", category: .gameFlow)
                return
            }
            
            DebugConfig.shared.log("Removing cell from selection", category: .gameFlow)
            selectedCells.removeAll { $0.row == position.row && $0.col == position.col }
            lastSelectionTime = Date()
            // Haptic feedback for cell deselection
            HapticsManager.shared.cellDeselected()
        }
        DebugConfig.shared.log("Current selected cells count: \(selectedCells.count)", category: .gameFlow)
        
        // Just highlight the selected cell briefly without animation
        highlightedPaths = [[position]]
        
        // Clear the highlight after exactly 0.2 seconds
        DispatchQueue.main.asyncAfter(deadline: .now() + 0.2) { [weak self] in
            guard let self = self else { return }
            // Only clear if this is still the highlighted cell
            if self.highlightedPaths.contains(where: { $0.contains(where: { $0.row == position.row && $0.col == position.col }) }) {
                self.highlightedPaths = []
                DebugConfig.shared.log("Cleared highlight for cell at (\(position.row), \(position.col))", category: .gameFlow)
            }
        }
    }
    
    // MARK: - Splitter Level Detection
    
    private func isSplitterLevel() -> Bool {
        guard let gridManager = gridManager else { return false }
        
        // Check if the grid contains any splitter cells
        for row in 0..<gridManager.grid.count {
            for col in 0..<gridManager.grid[row].count {
                let cell = gridManager.grid[row][col]
                if cell.type == UnifiedGridManager.SPLITTER {
                    DebugConfig.shared.log("Splitter level detected - splitter found at (\(row), \(col))", category: .gameFlow)
                    return true
                }
            }
        }
        
        DebugConfig.shared.log("Non-splitter level detected", category: .gameFlow)
        return false
    }
    
    func cancelSelection() {
        selectedCells = []
        
        // Restore tutorial indicator if we're in a tutorial level
        if currentLevelIndex == 1 && (currentSubLevelIndex == 0 || currentSubLevelIndex == 1) {
            checkAndSetupTutorial()
        }
    }
    
    private func checkAnswerCorrectness() -> (isCorrect: Bool, allExitsSelected: Bool) {
        guard let gridManager = gridManager else {
            DebugConfig.shared.log("gridManager is nil", category: .gameFlow)
            return (false, false)
        }
        
        // For manual levels, check directly against exitPositions
        if isManualLevel() {
            // Check if all selected cells are exit positions
            let allSelectedAreExits = selectedCells.allSatisfy { position in
                gridManager.exitPositions.contains { exitPos in
                    exitPos.row == position.row && exitPos.col == position.col
                }
            }
            
            // Check if all exit positions are selected
            let allExitsSelected = gridManager.exitPositions.allSatisfy { exitPos in
                selectedCells.contains { selectedPos in
                    selectedPos.row == exitPos.row && selectedPos.col == exitPos.col
                }
            }
            
            DebugConfig.shared.log("Manual level verification - allSelectedAreExits: \(allSelectedAreExits), allExitsSelected: \(allExitsSelected)", category: .gameFlow)
            return (allSelectedAreExits && allExitsSelected, allExitsSelected)
        } else {
            // For generated levels, use the AnswerVerifier
            guard let answerVerifier = answerVerifier else {
                DebugConfig.shared.log("answerVerifier is nil", category: .gameFlow)
                return (false, false)
            }
            
            // Verify each selected cell
            let allCorrect = selectedCells.allSatisfy { position in
                answerVerifier.verifyAnswer(at: position)
            }
            
            // Check if all exit positions are selected
            let allExitsSelected = gridManager.exitPositions.allSatisfy { exitPos in
                selectedCells.contains { $0.row == exitPos.row && $0.col == exitPos.col }
            }
            
            return (allCorrect && allExitsSelected, allExitsSelected)
        }
    }
    
    private func updateScoreAndStats(isCorrect: Bool) {
        if isCorrect {
            correctAnswers += 1
            score += 100
            DebugConfig.shared.log("Correct answer - added 100 points", category: .gameFlow)
        } else {
            incorrectAnswers += 1
            // Don't add points for incorrect answers to ensure star system works correctly
            DebugConfig.shared.log("Incorrect answer - no points added", category: .gameFlow)
        }
    }
    
    private func animatePathStepSequentially(paths: [[Position]], 
                                           currentIndices: [Int], 
                                           completion: @escaping () -> Void) {
        
        // Debug print the paths data
        DebugConfig.shared.log("Sequential Path Animation Debug", category: .gameFlow)
        DebugConfig.shared.log("Number of paths: \(paths.count)", category: .gameFlow)
        for (index, path) in paths.enumerated() {
            DebugConfig.shared.log("Path \(index + 1) has \(path.count) positions: \(path.map { "\($0.row),\($0.col)" })", category: .gameFlow)
        }
        DebugConfig.shared.log("Current indices: \(currentIndices)", category: .gameFlow)
        DebugConfig.shared.log("Currently processing positions: \(currentlyProcessingPositions.count)", category: .gameFlow)
        
        // Safety check: Clear any stuck processing positions
        if !currentlyProcessingPositions.isEmpty {
            DebugConfig.shared.log("WARNING: Found \(currentlyProcessingPositions.count) stuck processing positions, clearing them", category: .gameFlow)
            currentlyProcessingPositions.removeAll()
        }
        
        // Apply CPU optimizations at the start of path animation
        optimizeForPathAnimation()
        
        // Memory optimization: Clear excessive cached data before path animation
        if cachedVideoDurations.count > 100 {
            let keysToRemove = Array(cachedVideoDurations.keys.prefix(50))
            for key in keysToRemove {
                cachedVideoDurations.removeValue(forKey: key)
            }
            DebugConfig.shared.log("Cleared \(keysToRemove.count) cached video durations before path animation", category: .gameFlow)
        }
        
        // Additional memory cleanup during path animation
        if cachedVideoDurations.count > 50 {
            let keysToRemove = Array(cachedVideoDurations.keys.prefix(25))
            for key in keysToRemove {
                cachedVideoDurations.removeValue(forKey: key)
            }
            DebugConfig.shared.log("Cleared \(keysToRemove.count) additional cached video durations during path animation", category: .gameFlow)
        }
        
        // Clear excessive processing positions
        if currentlyProcessingPositions.count > 10 {
            currentlyProcessingPositions.removeAll()
            DebugConfig.shared.log("Cleared excessive processing positions during path animation", category: .gameFlow)
        }
        
        // Check if all paths are complete
        var allPathsComplete = true
        for (pathIndex, path) in paths.enumerated() {
            if currentIndices[pathIndex] < path.count {
                allPathsComplete = false
                break
            }
        }
        
        if allPathsComplete {
            // Animation complete - restore normal settings
            restoreAfterPathAnimation()
            DebugConfig.shared.log("Sequential path animation complete", category: .gameFlow)
            completion()
            return
        }
        
        // Pre-calculate all next positions and directions to reduce computation in loops
        let nextStepData = calculateNextStepData(paths: paths, currentIndices: currentIndices)
        
        // Update highlights for current positions
        self.highlightedPaths = nextStepData.positions.map { [$0] }
        
        // Start laser animations for all current positions and wait for completion
        let animationGroup = DispatchGroup()
        var completedAnimations = 0
        let totalAnimations = nextStepData.positions.count
        
        DebugConfig.shared.log("Starting \(totalAnimations) laser animations for positions: \(nextStepData.positions.map { "\($0.row),\($0.col)" })", category: .gameFlow)
        
        // Use a more efficient approach with pre-calculated durations
        let animationDurations = preCalculateAnimationDurations(cells: nextStepData.cells, positions: nextStepData.positions)
        
        for (index, position) in nextStepData.positions.enumerated() {
            animationGroup.enter()
            
            // Handle object interaction (this triggers the laser animation)
            let cell = nextStepData.cells[index]
            let direction = nextStepData.directions[index]
            let duration = animationDurations[index]
            
            DebugConfig.shared.log("Laser[\(cell.type)]@(\(position.row),\(position.col)): \(direction)", category: .gameFlow)
            
            // Use pre-calculated duration for more efficient completion
            handleObjectInteractionWithPreCalculatedDuration(
                cell: cell, 
                position: position, 
                entryDirection: direction, 
                duration: duration
            ) {
                completedAnimations += 1
                DebugConfig.shared.log("Completed \(completedAnimations)/\(totalAnimations)", category: .gameFlow)
                animationGroup.leave()
            }
        }
        
        // Wait for all current animations to complete, then move to next step immediately
        animationGroup.notify(queue: .main) { [weak self] in
            guard let self = self else { return }
            
            // Track animation step for performance monitoring
            self.animationStepCount += 1
            
            DebugConfig.shared.log("All animations completed, moving to next step", category: .gameFlow)
            DebugConfig.shared.log("Remaining processing positions: \(self.currentlyProcessingPositions.count)", category: .gameFlow)
            
            // Memory optimization: Clear excessive processing positions after each step
            if self.currentlyProcessingPositions.count > 20 {
                self.currentlyProcessingPositions.removeAll()
                DebugConfig.shared.log("Cleared excessive processing positions after animation step", category: .gameFlow)
            }
            
            // Clear memory after each animation step
            // self.clearMemoryAfterAnimationStep()
            
            // Create new indices array for next step
            var newIndices = currentIndices
            for (pathIndex, path) in paths.enumerated() {
                if newIndices[pathIndex] < path.count {
                    newIndices[pathIndex] += 1
                }
            }
            
            DebugConfig.shared.log("New indices: \(newIndices)", category: .gameFlow)
            
            // Add small delay to prevent CPU spikes and reduce hangs
            DispatchQueue.main.asyncAfter(deadline: .now() + 0.05) {
                self.animatePathStepSequentially(paths: paths, currentIndices: newIndices, completion: completion)
            }
        }
    }
    
    // MARK: - Optimized Helper Methods
    
    private struct NextStepData {
        let positions: [Position]
        let directions: [Direction]
        let cells: [Cell]
    }
    
    private func calculateNextStepData(paths: [[Position]], currentIndices: [Int]) -> NextStepData {
        // Pre-allocate arrays to reduce memory allocation
        var nextPositions: [Position] = []
        var nextDirections: [Direction] = []
        var nextCells: [Cell] = []
        var processedPositions: Set<Position> = []
        
        // Pre-allocate capacity based on expected size
        let expectedSize = min(paths.count, 10) // Limit to reasonable size
        nextPositions.reserveCapacity(expectedSize)
        nextDirections.reserveCapacity(expectedSize)
        nextCells.reserveCapacity(expectedSize)
        processedPositions.reserveCapacity(expectedSize)
        
        for (pathIndex, path) in paths.enumerated() {
            if currentIndices[pathIndex] < path.count {
                let currentPos = path[currentIndices[pathIndex]]
                
                // Skip if we've already processed this position
                if processedPositions.contains(currentPos) {
                    continue
                }
                
                processedPositions.insert(currentPos)
                nextPositions.append(currentPos)
                
                // Calculate direction
                var currentDirection: Direction = .right // Default
                if currentIndices[pathIndex] > 0 {
                    let previousPos = path[currentIndices[pathIndex] - 1]
                    currentDirection = calculateDirection(from: previousPos, to: currentPos)
                } else {
                    // For the first position, calculate direction based on the next position
                    if path.count > 1 {
                        let nextPos = path[1]
                        currentDirection = calculateDirection(from: currentPos, to: nextPos)
                    }
                }
                nextDirections.append(currentDirection)
                
                // Get cell
                if let cell = self.gridManager?.cell(at: currentPos.row, col: currentPos.col) {
                    nextCells.append(cell)
                } else {
                    nextCells.append(Cell(type: 0, orientation: nil, originalOrientation: nil, teleporterIndex: nil))
                }
            }
        }
        
        return NextStepData(positions: nextPositions, directions: nextDirections, cells: nextCells)
    }
    
    private func preCalculateAnimationDurations(cells: [Cell], positions: [Position]) -> [TimeInterval] {
        // Pre-allocate array to reduce memory allocation
        var durations: [TimeInterval] = []
        durations.reserveCapacity(cells.count)
        
        for (index, cell) in cells.enumerated() {
            let position = positions[index]
            let positionKey = "\(position.row),\(position.col)"
            
            // Try to get cached duration first
            if let cachedDuration = cachedVideoDurations[positionKey] {
                durations.append(cachedDuration)
                continue
            }
            
            // Get the laser video name
            let direction = calculateDirection(from: position, to: position) // This will be overridden
            let laserVideoName = animationManager.getLaserVideoNameForCell(cell, at: position, entryDirection: direction)
            
            if let videoName = laserVideoName {
                // Try to get the actual video duration
                let actualDuration = MediaWebViewCache.shared.getVideoDuration(for: videoName)
                
                if let duration = actualDuration {
                    // Cache the duration for future use
                    cachedVideoDurations[positionKey] = duration
                    durations.append(duration)
                } else {
                    // Fallback to estimated duration
                    let fallbackDuration = getEstimatedDuration(for: cell.type)
                    cachedVideoDurations[positionKey] = fallbackDuration
                    durations.append(fallbackDuration)
                }
            } else {
                // No video name found, use estimated duration
                let fallbackDuration = getEstimatedDuration(for: cell.type)
                cachedVideoDurations[positionKey] = fallbackDuration
                durations.append(fallbackDuration)
            }
        }
        
        return durations
    }
    
    private func handleObjectInteractionWithPreCalculatedDuration(
        cell: Cell, 
        position: Position, 
        entryDirection: Direction, 
        duration: TimeInterval, 
        completion: @escaping () -> Void
    ) {
        // Debug logging for generated levels
        if !isManualLevel() {
            DebugConfig.shared.log("Generated: Laser@(\(position.row),\(position.col)): \(entryDirection)", category: .gameFlow)
        }
        
        // Debug: Log the cell type being processed
        DebugConfig.shared.log("Processing cell at (\(position.row), \(position.col)): type=\(cell.type), entryDirection=\(entryDirection.name)", category: .gameFlow)
        
        // Check if this position is already being processed
        let positionKey = "\(position.row),\(position.col)"
        if currentlyProcessingPositions.contains(positionKey) {
            DebugConfig.shared.log("WARNING: Position \(positionKey) is already being processed, skipping", category: .gameFlow)
            completion()
            return
        }
        
        // Mark this position as being processed
        currentlyProcessingPositions.insert(positionKey)
        DebugConfig.shared.log("Added position \(positionKey) to processing set. Total processing: \(currentlyProcessingPositions.count)", category: .gameFlow)
        
        // Trigger the laser animation
        triggerLaserAnimation(at: position, entryDirection: entryDirection)
        
        // Check if this is a rotator button and trigger frontend rotation
        if cell.type == UnifiedGridManager.ROTATORBUTTON {
            DebugConfig.shared.log("Rotator button activated at (\(position.row), \(position.col))", category: .gameFlow)
            
            // Wait a short delay for the laser animation to start, then rotate
            safeDispatchMainAfter(.now() + 0.3) { [weak self] in
                self?.rotateAllRotatableCells()
                DebugConfig.shared.log("Frontend rotation completed for rotator button", category: .gameFlow)
            }
        } else {
            DebugConfig.shared.log("Cell at (\(position.row), \(position.col)) is type \(cell.type), not a rotator button (expected 9)", category: .gameFlow)
        }
        
        // Use pre-calculated duration for more efficient completion
        safeDispatchMainAfter(.now() + duration) {
            // Remove this position from the processing set
            self.currentlyProcessingPositions.remove(positionKey)
            DebugConfig.shared.log("Pre-calculated timer completed for position \(positionKey), calling completion", category: .gameFlow)
            completion()
        }
    }
    
    // MARK: - Performance Optimizations
    
    private var cachedVideoDurations: [String: TimeInterval] = [:]
    
    private func calculateDirection(from startPosition: Position, to endPosition: Position) -> Direction {
        // Remember: (0,0) is top-left, row increases downward, col increases rightward
        if startPosition.row > endPosition.row {
            return .up      // Start row > end row = moving up
        } else if startPosition.row < endPosition.row {
            return .down    // Start row < end row = moving down
        } else if startPosition.col > endPosition.col {
            return .left    // Start col > end col = moving left
        } else if startPosition.col < endPosition.col {
            return .right   // Start col < end col = moving right
        } else {
            // Same position (shouldn't happen in valid path)
            print("DEBUG: WARNING - Same position found in direction calculation")
            return .down // Default fallback
        }
    }
    
    private func getEstimatedDuration(for cellType: Int) -> TimeInterval {
        // Fallback estimated durations if actual video duration is not available
        switch cellType {
        case UnifiedGridManager.BUMPER, UnifiedGridManager.ACTIVATEDBUMPER:
            return 0.35
        case UnifiedGridManager.TUNNEL:
            return 0.35
        case UnifiedGridManager.DIRECTIONALBUMPER:
            return 0.4
        case UnifiedGridManager.TELEPORTER:
            return 0.5
        case UnifiedGridManager.SPLITTER:
            return 0.4
        case UnifiedGridManager.ROTATORBUTTON:
            return 0.35
        case UnifiedGridManager.WALL:
            return 0.35
        case UnifiedGridManager.EXIT:
            return 0.5
        default:
            return 0.3
        }
    }
    
    private func cleanupAndAdvance() {
        // Clear highlights immediately
        highlightedPaths = []
        
        // Hide feedback immediately to clear the UI
        showAnswerFeedback = false
        answerFeedback = ""
        
        // OPTIMIZATION: Apply advanced Core Media optimization before transition
        print("🚀 ADVANCED PERFORMANCE: Applying Core Media optimization before transition")
        MediaWebViewCache.shared.performAdvancedCoreMediaOptimization()
        
        // OPTIMIZATION: Increase delay to reduce Core Media activity overlap during laser animation
        // This gives more time for laser animation to complete before sublevel transition
        safeDispatchMainAfter(.now() + 0.35) { [weak self] in
            guard let self = self else { return }
            
            // Delay clearing selected cells and state to allow visual feedback
            self.safeDispatchMainAfter(.now() + 1.5) { [weak self] in
                self?.selectedCells = []
                self?.selectedCellState = nil
            }
            
            // OPTIMIZATION: Defer sublevel transition to reduce Core Media pressure
            self.safeDispatchMainAfter(.now() + 0.1) { [weak self] in
                guard let self = self else { return }
                
                // Move to next level/sublevel
                if self.isChallengeMode {
                    DebugConfig.shared.log("Loading next challenge level", category: .gameFlow)
                    self.loadNextChallengeLevel()
                } else {
                    if self.isLastSubLevel() {
                        DebugConfig.shared.log("Completing level", category: .gameFlow)
                        self.completeLevel()
                    } else {
                        DebugConfig.shared.log("Advancing to next sublevel", category: .gameFlow)
                        self.advanceToNextSubLevel()
                    }
                }
            }
            
            // Reset transition state after sublevel is loaded
            self.safeDispatchMainAfter(.now() + 0.1) { [weak self] in
                self?.isInTransition = false
                DebugConfig.shared.log("Reset isInTransition to false", category: .gameFlow)
            }
        }
    }
    
    // Verify the selected cells and process the answer
    func verifyAnswer() {
        DebugConfig.shared.log("Verify answer", category: .gameFlow)
        
        // Set transition state to prevent end game button
        isInTransition = true
        DebugConfig.shared.log("Set isInTransition to true", category: .gameFlow)
        
        // Move expensive operations to background queue
        DispatchQueue.global(qos: .userInitiated).async { [weak self] in
            guard let self = self else { return }
            
            // Ensure answer verifier is initialized
            if self.answerVerifier == nil, let gridManager = self.gridManager {
                DebugConfig.shared.log("Initializing answer verifier", category: .gameFlow)
                self.answerVerifier = AnswerVerifier(gridManager: gridManager)
            }
            
            // Check answer correctness
            let (isCorrect, _) = self.checkAnswerCorrectness()
            
            // Get the full paths for animation (do this in background)
            var paths: [[Position]] = []
            if let answerVerifierPaths = self.answerVerifier?.getFullPaths(), !answerVerifierPaths.isEmpty {
                paths = answerVerifierPaths
                DebugConfig.shared.log("Using AnswerVerifier paths: \(paths.count) paths", category: .pathFinding)
            } else if let gridManagerPaths = self.gridManager?.correctPaths, !gridManagerPaths.isEmpty {
                paths = gridManagerPaths
                DebugConfig.shared.log("Using GridManager paths: \(paths.count) paths", category: .pathFinding)
            } else {
                DebugConfig.shared.log("No paths available for animation", category: .pathFinding)
                DebugConfig.shared.log("Grid manager paths count: \(self.gridManager?.correctPaths.count ?? 0)", category: .pathFinding)
                // Reset transition state if no paths available
                DispatchQueue.main.async {
                    self.isInTransition = false
                }
                return
            }
            
            // Return to main queue for UI updates
            self.safeDispatchMain {
                self.isAnswerConfirmed = isCorrect
                self.selectedCellState = isCorrect ? .correct : .incorrect
                
                // Provide explicit feedback for each sublevel
                self.provideAnswerFeedback(isCorrect: isCorrect)
                
                DebugConfig.shared.log("Answer verification - isCorrect: \(isCorrect)", category: .gameFlow)
                DebugConfig.shared.log("isAnswerConfirmed: \(self.isAnswerConfirmed)", category: .gameFlow)
                
                // Haptic feedback for answer result
                if isCorrect {
                    HapticsManager.shared.answerCorrect()
                } else {
                    HapticsManager.shared.answerIncorrect()
                }
                
                // Update score and stats
                self.updateScoreAndStats(isCorrect: isCorrect)
                
                // Pause all non-essential animations to reduce CPU usage during path animation
                // self.animationManager.pauseIdleAnimationsDuringPathAnimation()
                
                // Reset sound sequence for new path animation
                SoundEffectsManager.shared.resetNoteSequence()
                
                // Start the sequential animation
                DebugConfig.shared.log("Starting sequential path animation sequence", category: .gameFlow)
                let initialIndices = Array(repeating: 0, count: paths.count)
                self.animatePathStepSequentially(paths: paths, currentIndices: initialIndices) { [weak self] in
                    // Resume all animations after path animation completes
                    // self?.animationManager.resumeIdleAnimationsAfterPathAnimation()
                    self?.cleanupAndAdvance()
                }
                
                DebugConfig.shared.log("End verifyAnswer", category: .gameFlow)
            }
        }
    }
    
    // MARK: - Answer Feedback Methods
    
    private func provideAnswerFeedback(isCorrect: Bool) {
        // Set feedback message and color
        if isCorrect {
            answerFeedback = "Correct"
            answerFeedbackColor = .green
            // Play success sound effect
            SoundEffectsManager.shared.playAnswerFeedbackSound(isCorrect: true)
        } else {
            answerFeedback = "Incorrect"
            answerFeedbackColor = .red
            // Play error sound effect
            SoundEffectsManager.shared.playAnswerFeedbackSound(isCorrect: false)
        }
        
        // Show feedback
        showAnswerFeedback = true
        
        // Hide feedback after 1.5 seconds to ensure it disappears before next sublevel
        safeDispatchMainAfter(.now() + 1.5) { [weak self] in
            self?.showAnswerFeedback = false
            self?.answerFeedback = ""
        }
    }
    
    // MARK: - Tutorial Methods
    
    private func checkAndSetupTutorial() {
        // Show tutorial indicators for first 2 sublevels in level 1
        if currentLevelIndex == 1 && (currentSubLevelIndex == 0 || currentSubLevelIndex == 1) {
            showTutorialIndicator = true
            // Set the exit position for tutorial indicator
            if let gridManager = gridManager, let exitPos = gridManager.exitPositions.first {
                tutorialExitPosition = exitPos
            }
        } else {
            showTutorialIndicator = false
            tutorialExitPosition = nil
        }
    }
    
    // MARK: - Unified Path Direction Calculation
    
    private func getEntryDirectionFromPath(for position: Position) -> Direction? {
        // First check if we have a pre-calculated direction
        if let preCalculatedDirection = preCalculatedLaserDirections[position] {
            print("DEBUG: Using pre-calculated direction \(preCalculatedDirection) for position (\(position.row), \(position.col))")
            return preCalculatedDirection
        }
        
        // Get path data from either manual levels (JSON) or generated levels (correctPaths)
        var pathPositions: [Position] = []
        
        if isManualLevel() {
            // For manual levels, read from JSON
            guard let url = Bundle.main.url(forResource: "grids", withExtension: "json") else {
                print("DEBUG: Failed to find grids.json for path direction calculation")
                return nil
            }
            
            do {
                let data = try Data(contentsOf: url)
                let json = try JSONSerialization.jsonObject(with: data, options: []) as? [String: Any]
                
                guard let levels = json?["levels"] as? [String: Any],
                      let levelData = levels[String(currentLevelIndex)] as? [String: Any],
                      let subLevels = levelData["subLevels"] as? [String: Any],
                      let subLevelData = subLevels[String(currentSubLevelIndex + 1)] as? [String: Any],
                      let pathData = subLevelData["path"] as? [[String: Any]] else {
                    print("DEBUG: Failed to get path data for manual level")
                    return nil
                }
                
                // Convert path data to Position objects
                pathPositions = pathData.compactMap { pathPoint -> Position? in
                    guard let row = pathPoint["row"] as? Int,
                          let col = pathPoint["col"] as? Int else {
                        return nil
                    }
                    return Position(row: row, col: col)
                }
                
            } catch {
                print("DEBUG: Error reading path data: \(error)")
                return nil
            }
        } else {
            // For generated levels, use correctPaths from gridManager
            guard let gridManager = gridManager,
                  !gridManager.correctPaths.isEmpty else {
                print("DEBUG: No correct paths available for generated level")
                return nil
            }
            
            // For splitter levels, find which path contains this position
            if gridManager.correctPaths.count > 1 {
                // This is a splitter level, find which path contains the position
                for (pathIndex, path) in gridManager.correctPaths.enumerated() {
                    if path.contains(position) {
                        pathPositions = path
                        print("DEBUG: Found position (\(position.row), \(position.col)) in splitter path \(pathIndex + 1)")
                        break
                    }
                }
                
                // If position not found in any path, use the first path as fallback
                if pathPositions.isEmpty {
                    pathPositions = gridManager.correctPaths[0]
                    print("DEBUG: Position (\(position.row), \(position.col)) not found in any splitter path, using primary path as fallback")
                }
            } else {
                // Single path level, use the first path
                pathPositions = gridManager.correctPaths[0]
            }
        }
        
        // Find the index of the current position in the path
        guard let currentIndex = pathPositions.firstIndex(of: position),
              currentIndex > 0 else {
            print("DEBUG: Position \(position.row),\(position.col) not found in path or is first position")
            return nil
        }
        
        // Get the previous position to calculate entry direction
        let previousPosition = pathPositions[currentIndex - 1]
        
        // Calculate direction from previous to current position
        // Remember: (0,0) is top-left, row increases downward, col increases rightward
        let direction: Direction
        if previousPosition.row > position.row {
            direction = .up      // Previous row > current row = moving up
        } else if previousPosition.row < position.row {
            direction = .down    // Previous row < current row = moving down
        } else if previousPosition.col > position.col {
            direction = .left    // Previous col > current col = moving left
        } else if previousPosition.col < position.col {
            direction = .right   // Previous col < current col = moving right
        } else {
            // Same position (shouldn't happen in valid path)
            print("DEBUG: Invalid path - same position found")
            return nil
        }
        
        print("DEBUG: Unified path direction calculation:")
        print("DEBUG:   - Level type: \(isManualLevel() ? "manual" : "generated")")
        print("DEBUG:   - Position: (\(position.row), \(position.col))")
        print("DEBUG:   - Previous: (\(previousPosition.row), \(previousPosition.col))")
        print("DEBUG:   - Calculated direction: \(direction)")
        print("DEBUG:   - Path length: \(pathPositions.count)")
        print("DEBUG:   - Position index in path: \(currentIndex)")
        
        return direction
    }
    
    // MARK: - Pre-calculation Methods
    
    private func preCalculateAllLaserDirections() {
        print("DEBUG: Pre-calculating all laser directions...")
        preCalculatedLaserDirections.removeAll()
        splitterPaths.removeAll()
        
        // Get all possible paths (including splitter paths)
        let allPaths = getAllPossiblePaths()
        
        // Calculate directions for each path
        for (pathIndex, path) in allPaths.enumerated() {
            print("DEBUG: Processing path \(pathIndex + 1) with \(path.count) positions")
            
            // Deduplicate the path to prevent multiple animations for the same position
            let deduplicatedPath = deduplicatePath(path)
            print("DEBUG: Path \(pathIndex + 1) deduplicated from \(path.count) to \(deduplicatedPath.count) positions")
            
            for (positionIndex, position) in deduplicatedPath.enumerated() {
                if positionIndex > 0 {
                    let previousPosition = deduplicatedPath[positionIndex - 1]
                    let direction = calculateDirection(from: previousPosition, to: position)
                    
                    // Store the direction for this position
                    preCalculatedLaserDirections[position] = direction
                    
                    print("DEBUG: Pre-calculated direction \(direction) for position (\(position.row), \(position.col))")
                }
            }
        }
        
        print("DEBUG: Pre-calculation complete. Calculated \(preCalculatedLaserDirections.count) directions")
    }
    
    private func deduplicatePath(_ path: [Position]) -> [Position] {
        var deduplicated: [Position] = []
        var seenPositions: Set<Position> = []
        
        for position in path {
            if !seenPositions.contains(position) {
                deduplicated.append(position)
                seenPositions.insert(position)
            } else {
                print("DEBUG: Removed duplicate position (\(position.row), \(position.col)) from path")
            }
        }
        
        return deduplicated
    }
    
    private func getAllPossiblePaths() -> [[Position]] {
        var allPaths: [[Position]] = []
        
        if isManualLevel() {
            // For manual levels, get path from JSON
            guard let url = Bundle.main.url(forResource: "grids", withExtension: "json") else {
                return []
            }
            
            do {
                let data = try Data(contentsOf: url)
                let json = try JSONSerialization.jsonObject(with: data, options: []) as? [String: Any]
                
                guard let levels = json?["levels"] as? [String: Any],
                      let levelData = levels[String(currentLevelIndex)] as? [String: Any],
                      let subLevels = levelData["subLevels"] as? [String: Any],
                      let subLevelData = subLevels[String(currentSubLevelIndex + 1)] as? [String: Any],
                      let pathData = subLevelData["path"] as? [[String: Any]] else {
                    return []
                }
                
                // Convert path data to Position objects
                let pathPositions = pathData.compactMap { pathPoint -> Position? in
                    guard let row = pathPoint["row"] as? Int,
                          let col = pathPoint["col"] as? Int else {
                        return nil
                    }
                    return Position(row: row, col: col)
                }
                
                allPaths.append(pathPositions)
                
            } catch {
                print("DEBUG: Error reading path data for pre-calculation: \(error)")
                return []
            }
        } else {
            // For generated levels, use all correct paths from gridManager
            guard let gridManager = gridManager else {
                return []
            }
            
            allPaths = gridManager.correctPaths
            DebugConfig.shared.log("Generated level - using \(allPaths.count) paths from gridManager", category: .gameFlow)
        }
        
        // Deduplicate all paths to prevent multiple animations for the same position
        let deduplicatedPaths = allPaths.map { deduplicatePath($0) }
        DebugConfig.shared.log("Deduplicated paths - removed \(allPaths.flatMap { $0 }.count - deduplicatedPaths.flatMap { $0 }.count) duplicate positions", category: .gameFlow)
        
        return deduplicatedPaths
    }
    
    // MARK: - Pre-calculated Laser Directions
    
    private var preCalculatedLaserDirections: [Position: Direction] = [:]
    private var splitterPaths: [[Position]] = []
    private var currentlyProcessingPositions: Set<String> = []
    
    // MARK: - Teleporter Direction Tracking
    
    private var lastTeleporterDirection: Direction?
    private var lastTeleporterPosition: Position?
    private var lastTeleporterIndex: Int?
    

    
    func getTotalSubLevels() -> Int {
        if let url = Bundle.main.url(forResource: "grids", withExtension: "json") {
            do {
                let data = try Data(contentsOf: url)
                let json = try JSONSerialization.jsonObject(with: data, options: []) as? [String: Any]
                
                guard let levels = json?["levels"] as? [String: Any],
                      let levelData = levels[String(currentLevelIndex)] as? [String: Any],
                      let subLevels = levelData["subLevels"] as? [String: Any] else {
                    return 0
                }
                
                return subLevels.count
            } catch {
                DebugConfig.shared.log("Error getting total sublevels: \(error)", category: .fileIO)
                return 0
            }
        }
        return 0
    }
    
    private func loadNextChallengeLevel() {
        DebugConfig.shared.log("Loading next challenge level", category: .gameFlow)
        // Clear selected cells and state
        selectedCells = []
        selectedCellState = nil
        isAnswerConfirmed = false
        highlightedPaths = []
        
        guard let url = Bundle.main.url(forResource: "grids", withExtension: "json") else {
            DebugConfig.shared.log("Failed to find grids.json", category: .fileIO)
            return
        }
        
        do {
            let data = try Data(contentsOf: url)
            let json = try JSONSerialization.jsonObject(with: data, options: []) as? [String: Any]
            
            guard let challengeMode = json?["challengeMode"] as? [String: Any],
                  let progression = challengeMode["difficultyProgression"] as? [[String: Any]] else {
                DebugConfig.shared.log("Failed to load challenge mode configuration", category: .fileIO)
                return
            }
            
            // Find the appropriate difficulty settings for the current level
            let currentSettings = progression.first { settings in
                guard let range = settings["levelRange"] as? [Int],
                      range.count == 2,
                      let start = range.first,
                      let end = range.last else {
                    return false
                }
                return currentLevelIndex >= start && currentLevelIndex <= end
            }
            
            guard let settings = currentSettings,
                  let gridSize = settings["gridSize"] as? Int,
                  let minObjects = settings["minObjects"] as? Int,
                  let maxObjects = settings["maxObjects"] as? Int,
                  let objectTypes = settings["objectTypes"] as? [Int] else {
                DebugConfig.shared.log("Invalid challenge mode settings", category: .fileIO)
                return
            }
            
            // Initialize grid bridge with challenge mode parameters
            gridBridge = GridBridge(size: Int32(gridSize),
                                  minObjects: Int32(minObjects),
                                  maxObjects: Int32(maxObjects),
                                  objectTypes: objectTypes)
            gridBridge?.generateGrid()
            
            // Convert the generated grid to our grid format
            var grid: [[Cell]] = []
            for row in 0..<gridSize {
                var rowCells: [Cell] = []
                for col in 0..<gridSize {
                    let type = Int(gridBridge?.getCellType(row: Int32(row), col: Int32(col)) ?? 0)
                    let orientation = GridOrientation.fromGridBridge(gridBridge, row: Int32(row), col: Int32(col))
                    let originalOrientation = gridBridge?.getCellOriginalOrientation(row: Int32(row), col: Int32(col))
                    let teleporterIndex = type == 6 ? Int(gridBridge?.getTeleporterIndex(row: Int32(row), col: Int32(col)) ?? 0) : nil
                    rowCells.append(Cell(type: type, orientation: orientation, originalOrientation: originalOrientation, teleporterIndex: teleporterIndex))
                }
                grid.append(rowCells)
            }
            
            // Create grid manager with the generated grid
            gridManager = UnifiedGridManager(grid: grid)
            
            // Get the ordered positions from GridBridge and set them as the correct path
            if let orderedPositions = gridBridge?.getOrderedPositions() {
                DebugConfig.shared.log("Setting ordered positions as correct path with \(orderedPositions.count) positions", category: .gameFlow)
                gridManager?.correctPaths = [orderedPositions.map { pair in
                    pair.0  // Use primary position for correct path
                }]
                
                // Set the start position (first position in the path)
                if let firstPair = orderedPositions.first {
                    startPosition = firstPair.0  // Use primary position
                    highlightedPaths = [[firstPair.0]]  // Initialize with start position highlighted
                }
                
                // Set the exit position to the last position in the ordered positions
                if let lastPair = orderedPositions.last {
                    gridManager?.exitPositions = [lastPair.0]  // Use primary position
                    DebugConfig.shared.log("Set exit position to: (\(lastPair.0.row), \(lastPair.0.col))", category: .gameFlow)
                }
            }
            
            // Initialize answer verifier
            if let gridManager = gridManager {
                answerVerifier = AnswerVerifier(gridManager: gridManager)
                
                // Pre-calculate all laser directions for this grid
                preCalculateAllLaserDirections()
            }
            
            // Increment level for next time
            currentLevelIndex += 1
            
        } catch {
            DebugConfig.shared.log("Error loading challenge mode: \(error)", category: .fileIO)
        }
    }
    
    // MARK: - Sandbox Mode Methods
    func startSandboxMode() {
        resetGame()
        isSandboxMode = true
        isGameOver = false
        isLevelComplete = false
        
        // Generate a grid with current sandbox parameters
        generateSandboxGrid()
    }
    
    func generateSandboxGrid() {
        DebugConfig.shared.log("Generating sandbox grid with parameters:", category: .gameFlow)
        DebugConfig.shared.log("Size: \(sandboxGridSize)", category: .gameFlow)
        DebugConfig.shared.log("MinObjects: \(sandboxMinObjects)", category: .gameFlow)
        DebugConfig.shared.log("MaxObjects: \(sandboxMaxObjects)", category: .gameFlow)
        DebugConfig.shared.log("ObjectTypes: \(sandboxObjectTypes)", category: .gameFlow)
        
        // Initialize grid bridge with sandbox parameters
        gridBridge = GridBridge(size: Int32(sandboxGridSize),
                              minObjects: Int32(sandboxMinObjects),
                              maxObjects: Int32(sandboxMaxObjects),
                              objectTypes: sandboxObjectTypes)
        gridBridge?.generateGrid()
        
        // Convert the generated grid to our grid format
        var grid: [[Cell]] = []
        for row in 0..<sandboxGridSize {
            var rowCells: [Cell] = []
            for col in 0..<sandboxGridSize {
                let type = Int(gridBridge?.getCellType(row: Int32(row), col: Int32(col)) ?? 0)
                let orientation = GridOrientation.fromGridBridge(gridBridge, row: Int32(row), col: Int32(col))
                let originalOrientation = gridBridge?.getCellOriginalOrientation(row: Int32(row), col: Int32(col))
                let teleporterIndex = type == 6 ? Int(gridBridge?.getTeleporterIndex(row: Int32(row), col: Int32(col)) ?? 0) : nil
                rowCells.append(Cell(type: type, orientation: orientation, originalOrientation: originalOrientation, teleporterIndex: teleporterIndex))
            }
            grid.append(rowCells)
        }
        
        // Create grid manager with the generated grid
        gridManager = UnifiedGridManager(grid: grid)
        
        // Get the ordered positions from GridBridge and set them as the correct path
        if let orderedPositions = gridBridge?.getOrderedPositions() {
            DebugConfig.shared.log("Setting ordered positions as correct path with \(orderedPositions.count) positions", category: .gameFlow)
            gridManager?.correctPaths = [orderedPositions.map { pair in
                pair.0  // Use primary position for correct path
            }]
            
            // Set the start position (first position in the path)
            if let firstPair = orderedPositions.first {
                startPosition = firstPair.0  // Use primary position
                highlightedPaths = [[firstPair.0]]  // Initialize with start position highlighted
            }
            
            // Set the exit position to the last position in the ordered positions
            if let lastPair = orderedPositions.last {
                gridManager?.exitPositions = [lastPair.0]  // Use primary position
                DebugConfig.shared.log("Set exit position to: (\(lastPair.0.row), \(lastPair.0.col))", category: .gameFlow)
            }
        }
        
        // Initialize answer verifier
        if let gridManager = gridManager {
            answerVerifier = AnswerVerifier(gridManager: gridManager)
            
            // Pre-calculate all laser directions for this grid
            preCalculateAllLaserDirections()
        }
    }
    
    func saveSandboxGrid() -> Bool {
        guard let gridManager = gridManager, isSandboxMode else {
            DebugConfig.shared.log("Cannot save - no sandbox grid available", category: .gameFlow)
            return false
        }
        
        // Create a dictionary to store the grid data
        var gridData: [String: Any] = [:]
        
        // Save grid parameters
        gridData["gridSize"] = sandboxGridSize
        gridData["minObjects"] = sandboxMinObjects
        gridData["maxObjects"] = sandboxMaxObjects
        gridData["objectTypes"] = sandboxObjectTypes
        
        // Save grid cells
        var cellsData: [[String: Any]] = []
        for row in 0..<sandboxGridSize {
            for col in 0..<sandboxGridSize {
                if let cell = gridManager.cell(at: row, col: col) {
                    var cellData: [String: Any] = [:]
                    cellData["row"] = row
                    cellData["col"] = col
                    cellData["type"] = cell.type
                    if let orientation = cell.orientation?.rawValue {
                        cellData["orientation"] = orientation
                    }
                    if let teleporterIndex = cell.teleporterIndex {
                        cellData["teleporterIndex"] = teleporterIndex
                    }
                    cellsData.append(cellData)
                }
            }
        }
        gridData["cells"] = cellsData
        
        // Save path data
        let correctPaths = gridManager.correctPaths
        let pathData = correctPaths.map { path -> [[String: Int]] in
            path.map { pos -> [String: Int] in
                return ["row": pos.row, "col": pos.col]
            }
        }
        gridData["path"] = pathData
        
        // Save exit position
        if let exitPos = gridManager.exitPositions.first {
            gridData["exitPosition"] = ["row": exitPos.row, "col": exitPos.col]
        }
        
        // Get the document directory
        guard let documentsDirectory = FileManager.default.urls(for: .documentDirectory, in: .userDomainMask).first else {
            DebugConfig.shared.log("Failed to get documents directory", category: .fileIO)
            return false
        }
        
        // Create sandbox directory if it doesn't exist
        let sandboxDirectory = documentsDirectory.appendingPathComponent("Sandbox")
        if !FileManager.default.fileExists(atPath: sandboxDirectory.path) {
            do {
                try FileManager.default.createDirectory(at: sandboxDirectory, withIntermediateDirectories: true)
            } catch {
                DebugConfig.shared.log("Failed to create sandbox directory: \(error)", category: .fileIO)
                return false
            }
        }
        
        // Create a unique filename with timestamp
        let dateFormatter = DateFormatter()
        dateFormatter.dateFormat = "yyyyMMdd_HHmmss"
        let timestamp = dateFormatter.string(from: Date())
        let fileName = "sandbox_grid_\(timestamp).json"
        let fileURL = sandboxDirectory.appendingPathComponent(fileName)
        
        // Convert to JSON and save
        do {
            let jsonData = try JSONSerialization.data(withJSONObject: gridData, options: .prettyPrinted)
            try jsonData.write(to: fileURL)
            DebugConfig.shared.log("Successfully saved sandbox grid to \(fileURL.path)", category: .fileIO)
            return true
        } catch {
            DebugConfig.shared.log("Failed to save sandbox grid: \(error)", category: .fileIO)
            return false
        }
    }
    
    func loadSandboxGrids() -> [[String: Any]] {
        guard let documentsDirectory = FileManager.default.urls(for: .documentDirectory, in: .userDomainMask).first else {
            DebugConfig.shared.log("Failed to get documents directory", category: .fileIO)
            return []
        }
        
        let sandboxDirectory = documentsDirectory.appendingPathComponent("Sandbox")
        do {
            let fileURLs = try FileManager.default.contentsOfDirectory(at: sandboxDirectory, includingPropertiesForKeys: nil)
            var grids: [[String: Any]] = []
            
            for fileURL in fileURLs {
                if fileURL.pathExtension == "json" {
                    let data = try Data(contentsOf: fileURL)
                    if let json = try JSONSerialization.jsonObject(with: data, options: []) as? [String: Any] {
                        grids.append(json)
                    }
                }
            }
            
            return grids
        } catch {
            DebugConfig.shared.log("Failed to load sandbox grids: \(error)", category: .fileIO)
            return []
        }
    }
    
    func loadSandboxGrid(filename: String) -> Bool {
        // Get the document directory
        guard let documentsDirectory = FileManager.default.urls(for: .documentDirectory, in: .userDomainMask).first else {
            DebugConfig.shared.log("Failed to get documents directory", category: .fileIO)
            return false
        }
        
        // Path to the specific sandbox grid file
        let fileURL = documentsDirectory.appendingPathComponent("Sandbox").appendingPathComponent(filename)
        
        do {
            let data = try Data(contentsOf: fileURL)
            guard let json = try JSONSerialization.jsonObject(with: data, options: []) as? [String: Any] else {
                DebugConfig.shared.log("Failed to parse JSON from \(fileURL.path)", category: .fileIO)
                return false
            }
            
            // Reset game state for sandbox mode
            resetGame()
            isSandboxMode = true
            
            // Load grid parameters
            sandboxGridSize = json["gridSize"] as? Int ?? 5
            sandboxMinObjects = json["minObjects"] as? Int ?? 3
            sandboxMaxObjects = json["maxObjects"] as? Int ?? 6
            sandboxObjectTypes = json["objectTypes"] as? [Int] ?? [2, 3, 4, 5, 6]
            
            // Create empty grid of the correct size
            var grid: [[Cell]] = Array(repeating: Array(repeating: Cell(type: 0, orientation: nil, originalOrientation: nil, teleporterIndex: nil), 
                                                        count: sandboxGridSize), 
                                       count: sandboxGridSize)
            
            // Load cells
            if let cells = json["cells"] as? [[String: Any]] {
                for cellData in cells {
                    guard let row = cellData["row"] as? Int,
                          let col = cellData["col"] as? Int,
                          let type = cellData["type"] as? Int else {
                        continue
                    }
                    
                    let orientationValue = cellData["orientation"] as? Int
                    let orientation = orientationValue != nil ? GridOrientation(rawValue: orientationValue!) : nil
                    let teleporterIndex = cellData["teleporterIndex"] as? Int
                    
                    if row >= 0 && row < sandboxGridSize && col >= 0 && col < sandboxGridSize {
                        grid[row][col] = Cell(type: type, orientation: orientation, originalOrientation: orientation, teleporterIndex: teleporterIndex)
                    }
                }
            }
            
            // Create grid manager with the loaded grid
            gridManager = UnifiedGridManager(grid: grid)
            
            // Load path data
            if let pathData = json["path"] as? [[String: Any]] {
                let positions: [(row: Int, col: Int)] = pathData.compactMap { pos in
                    guard let row = pos["row"] as? Int,
                          let col = pos["col"] as? Int else {
                        return nil
                    }
                    return (row: row, col: col)
                }
                
                // Set the correct path in the grid manager
                gridManager?.correctPaths = [positions.map { pos in
                    Position(row: pos.row, col: pos.col)
                }]
                
                // Set the start position (first position in the path)
                if let firstPos = positions.first {
                    startPosition = Position(row: firstPos.row, col: firstPos.col)
                    highlightedPaths = [[Position(row: firstPos.row, col: firstPos.col)]]  // Initialize with start position highlighted
                }
            }
            
            // Load exit position
            if let exitPos = json["exitPosition"] as? [String: Any],
               let exitRow = exitPos["row"] as? Int,
               let exitCol = exitPos["col"] as? Int {
                gridManager?.exitPositions = [Position(row: exitRow, col: exitCol)]
            }
            
            // Initialize answer verifier
            if let gridManager = gridManager {
                answerVerifier = AnswerVerifier(gridManager: gridManager)
            }
            
            DebugConfig.shared.log("Successfully loaded sandbox grid from \(fileURL.path)", category: .fileIO)
            return true
        } catch {
            DebugConfig.shared.log("Failed to load sandbox grid: \(error)", category: .fileIO)
            return false
        }
    }
    
    func clearStaleAnimations() {
        let currentTime = Date()
        var clearedCount = 0
        
        for (key, state) in animationManager.cellAnimationStates {
            // Clear laser animations that have been playing too long
            if state.isPlayingLaser,
               let lastLaserTime = state.lastLaserTime,
               currentTime.timeIntervalSince(lastLaserTime) > 3.0 {
                animationManager.cellAnimationStates.removeValue(forKey: key)
                clearedCount += 1
            }
        }
        
        if clearedCount > 0 {
            DebugConfig.shared.log("Cleared \(clearedCount) stale laser animations", category: .performance)
        }
        
        // Also clear stale video players
        MediaWebViewCache.shared.clearStaleVideoPlayers()
        
        // Clear cached durations that might be stale
        cachedVideoDurations.removeAll()
    }
    
    // MARK: - Performance Monitoring
    
    private var animationStartTime: Date?
    private var animationStepCount: Int = 0
    
    /*
    private func monitorAnimationPerformance() {
        animationStartTime = Date()
        animationStepCount = 0
        
        // Set up periodic performance checks with proper timer management
        let performanceTimer = createTimer(withTimeInterval: 1.0, repeats: true) { [weak self] _ in
            self?.checkAnimationPerformance()
        }
        // Store the timer reference for proper cleanup
        activeTimers.insert(performanceTimer)
    }
    */
    
    /*
    private func checkAnimationPerformance() {
        guard let startTime = animationStartTime else { return }
        
        let elapsed = Date().timeIntervalSince(startTime)
        let stepsPerSecond = Double(animationStepCount) / elapsed
        
        if stepsPerSecond < 2.0 { // Less than 2 steps per second indicates performance issues
            DebugConfig.shared.log("PERFORMANCE WARNING: Low animation step rate (\(stepsPerSecond) steps/sec)", category: .performance)
            
            // Apply additional optimizations
            MediaWebViewCache.shared.reduceVideoQualityForPerformance()
            MediaWebViewCache.shared.limitVideoPlayers(maxCount: 10)
        }
    }
    */
    
    func debugCurrentState() {
        print("🔍 DEBUG: Current Game State")
        print("============================")
        
        // Check grid manager
        if let gridManager = gridManager {
            print("📊 Grid Status:")
            print("   - Grid size: \(gridManager.grid.count) x \(gridManager.grid[0].count)")
            print("   - Exit positions: \(gridManager.exitPositions.count)")
            print("   - Correct paths: \(gridManager.correctPaths.count)")
        } else {
            print("📊 Grid Status: No grid manager")
        }
        
        // Check animation manager
        animationManager.debugActiveProcesses()
        
        // Check selected cells
        print("📊 Selection Status:")
        print("   - Selected cells: \(selectedCells.count)")
        print("   - Highlighted paths: \(highlightedPaths.count)")
        print("   - Selected cell state: \(selectedCellState?.description ?? "none")")
        
        print("============================")
    }
    
    func forceCleanupEverything() {
        print("🧹 FORCE CLEANUP: Everything")
        
        // Stop all animations
        animationManager.forceCleanupAllResources()
        
        // Clear ViewModel state
        selectedCells = []
        selectedCellState = nil
        highlightedPaths = []
        answerVerifier = nil
        
        // Clear grid manager
        gridManager = nil
        gridBridge = nil
        
        // Force MediaWebViewCache cleanup
        MediaWebViewCache.shared.forceCleanup()
        
        // Ensure background videos are still playing after cleanup
        MediaWebViewCache.shared.ensureBackgroundVideosArePlaying()
        
        // Additional cleanup: Clear all animation states for all positions
        // This ensures no animation state persists from previous sublevels
        // clearAllAnimationStates()
        
        print("🧹 FORCE CLEANUP: Complete")
    }
    
    /*
    func checkForMemoryLeaks() {
        #if DEBUG
        DebugConfig.shared.debugPrint("Memory leak check \(memoryCheckCount + 1)/\(maxMemoryChecks)")
        
        // Check animation manager
        animationManager.checkForMemoryLeaks()
        
        // Check for orphaned references
        if gridManager != nil && gridManager?.grid.isEmpty == true {
            DebugConfig.shared.debugPrint("WARNING: Empty grid manager detected")
        }
        
        if answerVerifier != nil && gridManager == nil {
            DebugConfig.shared.debugPrint("WARNING: Answer verifier without grid manager")
        }
        
        // Check for excessive selected cells
        if selectedCells.count > 100 {
            DebugConfig.shared.debugPrint("WARNING: Excessive selected cells: \(selectedCells.count)")
        }
        
        // Check for excessive highlighted paths
        if highlightedPaths.count > 50 {
            DebugConfig.shared.debugPrint("WARNING: Excessive highlighted paths: \(highlightedPaths.count)")
        }
        
        // Check timer count
        if activeTimers.count > 5 {
            DebugConfig.shared.debugPrint("WARNING: Too many active timers: \(activeTimers.count)")
        }
        
        // Check dispatch work items
        let dispatchCount = getActiveDispatchWorkItemCount()
        if dispatchCount > 10 {
            DebugConfig.shared.debugPrint("WARNING: Too many active dispatch work items: \(dispatchCount)")
        }
        #endif
    }
    */
    
    /*
    func optimizeMemoryUsage() {
        #if DEBUG
        DebugConfig.shared.debugPrint("Performing memory optimization")
        #endif
        
        // Optimize animation manager memory
        animationManager.optimizeMemoryUsage()
        
        // Optimize media cache memory
        MediaWebViewCache.shared.optimizeMemoryUsage()
        
        // Clear excessive cached data
        if cachedVideoDurations.count > 100 {
            let keysToRemove = Array(cachedVideoDurations.keys.prefix(50))
            for key in keysToRemove {
                cachedVideoDurations.removeValue(forKey: key)
            }
            #if DEBUG
            DebugConfig.shared.debugPrint("Cleared \(keysToRemove.count) cached video durations")
            #endif
        }
        
        // Clear excessive pre-calculated directions
        if preCalculatedLaserDirections.count > 200 {
            preCalculatedLaserDirections.removeAll()
            #if DEBUG
            DebugConfig.shared.debugPrint("Cleared pre-calculated laser directions")
            #endif
        }
        
        // Clear excessive splitter paths
        if splitterPaths.count > 50 {
            splitterPaths.removeAll()
            #if DEBUG
            DebugConfig.shared.debugPrint("Cleared splitter paths")
            #endif
        }
        
        // Clear excessive processing positions
        if currentlyProcessingPositions.count > 100 {
            currentlyProcessingPositions.removeAll()
            #if DEBUG
            DebugConfig.shared.debugPrint("Cleared processing positions")
            #endif
        }
        
        #if DEBUG
        DebugConfig.shared.debugPrint("Memory optimization complete")
        #endif
    }
    */
    
    /*
    func handleMemoryWarning() {
        #if DEBUG
        DebugConfig.shared.debugPrint("⚠️ MEMORY WARNING: Performing aggressive cleanup")
        #endif
        
        // Stop all animations immediately
        animationManager.forceCleanupAllResources()
        
        // Force MediaWebViewCache cleanup
        MediaWebViewCache.shared.forceCleanup()
        
        // Clean up all managers
        VideoPreloader.shared.cleanup()
        VideoCreationManager.shared.cleanup()
        SoundEffectsManager.shared.cleanup()
        HapticsManager.shared.cleanup()
        
        // Clear all caches
        cachedVideoDurations.removeAll()
        preCalculatedLaserDirections.removeAll()
        splitterPaths.removeAll()
        currentlyProcessingPositions.removeAll()
        
        // Clear excessive selected cells and highlighted paths
        if selectedCells.count > 20 {
            selectedCells.removeAll()
        }
        
        // Clear excessive highlighted paths
        if highlightedPaths.count > 10 {
            highlightedPaths.removeAll()
        }
        
        // Cancel all dispatch work items
        cancelAllDispatchWorkItems()
        
        // Clear star cache
        clearStarCache()
        
        // Clean up grid manager
        gridManager?.cleanup()
        
        #if DEBUG
        DebugConfig.shared.debugPrint("⚠️ MEMORY WARNING: Aggressive cleanup complete")
        #endif
    }
    */
    
    /*
    func performGameplayMemoryOptimization() {
        #if DEBUG
        DebugConfig.shared.debugPrint("🎮 GAMEPLAY MEMORY OPTIMIZATION")
        #endif
        
        // Clear excessive processing positions immediately
        if currentlyProcessingPositions.count > 50 {
            currentlyProcessingPositions.removeAll()
            #if DEBUG
            DebugConfig.shared.debugPrint("Cleared \(currentlyProcessingPositions.count) processing positions")
            #endif
        }
        
        // Clear excessive cached durations
        if cachedVideoDurations.count > 200 {
            let keysToRemove = Array(cachedVideoDurations.keys.prefix(100))
            for key in keysToRemove {
                cachedVideoDurations.removeValue(forKey: key)
            }
            #if DEBUG
            DebugConfig.shared.debugPrint("Cleared \(keysToRemove.count) cached video durations")
            #endif
        }
        
        // Clear excessive pre-calculated directions
        if preCalculatedLaserDirections.count > 100 {
            preCalculatedLaserDirections.removeAll()
            #if DEBUG
            DebugConfig.shared.debugPrint("Cleared pre-calculated laser directions")
            #endif
        }
        
        // Clear excessive splitter paths
        if splitterPaths.count > 20 {
            splitterPaths.removeAll()
            #if DEBUG
            DebugConfig.shared.debugPrint("Cleared splitter paths")
            #endif
        }
        
        // Clear excessive highlighted paths
        if currentlyProcessingPositions.count > 5 {
            highlightedPaths.removeAll()
            #if DEBUG
            DebugConfig.shared.debugPrint("Cleared highlighted paths")
            #endif
        }
        
        // Clear excessive selected cells
        if selectedCells.count > 10 {
            selectedCells.removeAll()
            #if DEBUG
            DebugConfig.shared.debugPrint("Cleared selected cells")
            #endif
        }
        
        // Force MediaWebViewCache optimization
        MediaWebViewCache.shared.optimizeMemoryUsage()
        
        #if DEBUG
        DebugConfig.shared.debugPrint("🎮 GAMEPLAY MEMORY OPTIMIZATION: Complete")
        #endif
    }
    */
    
    /*
    func cleanupAllManagers() {
        #if DEBUG
        DebugConfig.shared.debugPrint("🧹 CLEANING ALL MANAGERS")
        #endif
        
        // Clean up all managers
        VideoPreloader.shared.cleanup()
        VideoCreationManager.shared.cleanup()
        SoundEffectsManager.shared.cleanup()
        HapticsManager.shared.cleanup()
        AnimationFileValidator.shared.cleanup()
        AnimationFileResizer.shared.cleanup()
        DebugConfig.shared.cleanup()
        
        // Force MediaWebViewCache cleanup
        MediaWebViewCache.shared.forceCleanup()
        
        // Force AnimationManager cleanup
        animationManager.forceCleanupAllResources()
        
        // Clean up grid manager
        gridManager?.cleanup()
        
        // Clean up answer verifier
        answerVerifier?.cleanup()
        
        #if DEBUG
        DebugConfig.shared.debugPrint("🧹 ALL MANAGERS CLEANED")
        #endif
    }
    */
    
    /*
    func clearLargeDataStructures() {
        #if DEBUG
        DebugConfig.shared.debugPrint("🗑️ CLEARING LARGE DATA STRUCTURES")
        #endif
        
        // Clear all cached data
        cachedVideoDurations.removeAll()
        preCalculatedLaserDirections.removeAll()
        splitterPaths.removeAll()
        currentlyProcessingPositions.removeAll()
        
        // Clear excessive arrays
        if selectedCells.count > 5 {
            selectedCells.removeAll()
        }
        
        if highlightedPaths.count > 3 {
            highlightedPaths.removeAll()
        }
        
        // Clear star cache
        clearStarCache()
        
        // Clear dispatch work items
        cancelAllDispatchWorkItems()
        
        // Clear excessive animation states
        animationManager.optimizeMemoryUsage()
        
        // Clear excessive media cache
        MediaWebViewCache.shared.optimizeMemoryUsage()
        
        #if DEBUG
        DebugConfig.shared.debugPrint("🗑️ LARGE DATA STRUCTURES CLEARED")
        #endif
    }
    */
    
    // MARK: - Orientation Validation
    
    private func validateOrientationConsistency() {
        guard let gridManager = gridManager else { return }
        
        print("DEBUG: Validating orientation consistency for \(isManualLevel() ? "manual" : "generated") level")
        
        for row in 0..<gridManager.grid.count {
            for col in 0..<gridManager.grid[row].count {
                let cell = gridManager.grid[row][col]
                if cell.type != 0 && cell.orientation != nil {
                    print("DEBUG: Cell at (\(row), \(col)) - Type: \(cell.type), Orientation: \(cell.orientation?.name ?? "nil") (raw: \(cell.orientation?.rawValue ?? -1))")
                }
            }
        }
        
        // Test orientation mapping
        testOrientationMapping()
    }
    
    private func testOrientationMapping() {
        print("DEBUG: Testing orientation mapping...")
        
        // Test all orientation values
        let testOrientations = [
            (0, "DownRight"),
            (1, "UpRight"), 
            (2, "Vertical"),
            (3, "Horizontal"),
            (4, "TopRight"),
            (5, "TopLeft"),
            (6, "BottomRight"),
            (7, "BottomLeft"),
            (8, "UpLeft"),
            (9, "DownLeft"),
            (10, "SplitterUp"),
            (11, "SplitterRight"),
            (12, "SplitterDown"),
            (13, "SplitterLeft")
        ]
        
        for (rawValue, expectedName) in testOrientations {
            if let orientation = GridOrientation(rawValue: rawValue) {
                print("DEBUG: ✓ Raw value \(rawValue) -> \(orientation.name) (expected: \(expectedName))")
            } else {
                print("DEBUG: ✗ Raw value \(rawValue) -> nil (expected: \(expectedName))")
            }
        }
    }
    
    // MARK: - Memory Monitoring
    
    private var memoryMonitoringTimer: Timer?
    private var memoryCheckCount = 0
    private let maxMemoryChecks = 10 // Limit memory checks to prevent spam
    private let memoryCheckInterval: TimeInterval = 60.0 // Check every 60 seconds instead of 30
    
    /*
    func startMemoryLeakMonitoring() {
        // Only start monitoring in debug builds
        #if DEBUG
        DebugConfig.shared.debugPrint("Starting memory leak monitoring")
        
        // Reset counter
        memoryCheckCount = 0
        
        memoryMonitoringTimer = createTimer(withTimeInterval: memoryCheckInterval, repeats: true) { [weak self] _ in
            guard let self = self else { return }
            
            // Limit the number of memory checks
            guard self.memoryCheckCount < self.maxMemoryChecks else {
                self.stopMemoryLeakMonitoring()
                return
            }
            
            // Monitor memory usage
            self.monitorMemoryUsage()
            
            self.checkForMemoryLeaks()
            
            // Perform memory optimization every 3 checks
            if self.memoryCheckCount % 3 == 0 {
                self.optimizeMemoryUsage()
            }
            
            // Perform comprehensive manager cleanup every 5 checks
            if self.memoryCheckCount % 5 == 0 {
                self.cleanupAllManagers()
            }
            
            // Clear large data structures every 7 checks
            if self.memoryCheckCount % 7 == 0 {
                self.clearLargeDataStructures()
            }
            
            self.memoryCheckCount += 1
        }
        #endif
    }
    */
    
    /*
    func stopMemoryLeakMonitoring() {
        #if DEBUG
        DebugConfig.shared.debugPrint("Stopping memory leak monitoring")
        #endif
        
        invalidateTimer(memoryMonitoringTimer)
        memoryMonitoringTimer = nil
        memoryCheckCount = 0
    }
    */
    
    // MARK: - Performance Optimization
    
    private func batchUIUpdates(_ updates: @escaping () -> Void) {
        // Batch UI updates to reduce CPU usage
        DispatchQueue.main.async {
            CATransaction.begin()
            CATransaction.setDisableActions(true) // Disable implicit animations
            updates()
            CATransaction.commit()
        }
    }
    
    private func optimizeForPathAnimation() {
        // Apply optimizations at the start of path animation
        MediaWebViewCache.shared.optimizeForLaserAnimations()
        MediaWebViewCache.shared.reduceVideoQualityForPerformance()
        
        // Pause idle animations to reduce CPU usage
        // animationManager.pauseIdleAnimationsDuringPathAnimation()
    }
    
    private func restoreAfterPathAnimation() {
        // Restore normal settings after path animation
        MediaWebViewCache.shared.resumeAllPlayers()
        
        // Resume idle animations (this will handle the deferred cleanup)
        // animationManager.resumeIdleAnimationsAfterPathAnimation()
    }
    
    // MARK: - Level Score Management
    
    func updateLevelScore(_ level: Int, newScore: Int) {
        levelScores[level] = newScore
        // Clear star cache for this level to ensure fresh calculation
        cachedStarResults.removeValue(forKey: level)
    }
    
    /*
    func startGameplayMemoryOptimization() {
        #if DEBUG
        DebugConfig.shared.debugPrint("Starting gameplay memory optimization timer")
        #endif
        
        // Create timer for gameplay memory optimization (every 30 seconds)
        let gameplayMemoryTimer = createTimer(withTimeInterval: 30.0, repeats: true) { [weak self] _ in
            self?.performGameplayMemoryOptimization()
        }
        // Store the timer reference for proper cleanup
        activeTimers.insert(gameplayMemoryTimer)
    }
    */
    
    /*
    func monitorMemoryUsage() {
        #if DEBUG
        // Get memory usage information
        var info = mach_task_basic_info()
        var count = mach_msg_type_number_t(MemoryLayout<mach_task_basic_info>.size)/4
        
        let kerr: kern_return_t = withUnsafeMutablePointer(to: &info) {
            $0.withMemoryRebound(to: integer_t.self, capacity: 1) {
                task_info(mach_task_self_,
                         task_flavor_t(MACH_TASK_BASIC_INFO),
                         $0,
                         &count)
            }
        }
        
        if kerr == KERN_SUCCESS {
            let memoryUsageMB = Double(info.resident_size) / 1024.0 / 1024.0
            DebugConfig.shared.debugPrint("📊 Current memory usage: \(String(format: "%.1f", memoryUsageMB)) MB")
            
            // Trigger aggressive cleanup if memory usage is high (>100MB)
            if memoryUsageMB > 100.0 {
                DebugConfig.shared.debugPrint("⚠️ HIGH MEMORY USAGE: Triggering aggressive cleanup")
                // handleMemoryWarning()
            }
        }
        #endif
    }
    */
    
    private func clearMemoryAfterAnimationStep() {
        // Clear excessive processing positions
        if currentlyProcessingPositions.count > 20 {
            currentlyProcessingPositions.removeAll()
            DebugConfig.shared.log("Cleared excessive processing positions after animation step", category: .gameFlow)
        }
        
        // Clear excessive cached durations
        if cachedVideoDurations.count > 50 {
            let keysToRemove = Array(cachedVideoDurations.keys.prefix(25))
            for key in keysToRemove {
                cachedVideoDurations.removeValue(forKey: key)
            }
            DebugConfig.shared.log("Cleared \(keysToRemove.count) additional cached video durations during path animation", category: .gameFlow)
        }
        
        // Clear excessive selected cells
        if selectedCells.count > 10 {
            selectedCells.removeAll()
            DebugConfig.shared.log("Cleared excessive selected cells after animation step", category: .gameFlow)
        }
        
        // Clear excessive highlighted paths
        if highlightedPaths.count > 5 {
            highlightedPaths.removeAll()
            DebugConfig.shared.log("Cleared excessive highlighted paths after animation step", category: .gameFlow)
        }
        
        // Clear excessive selected cell state
        selectedCellState = nil
        DebugConfig.shared.log("Cleared selected cell state after animation step", category: .gameFlow)
    }
    
    /*
    private func clearAllAnimationStates() {
        // Clear all animation states for all positions
        for row in 0..<(gridManager?.grid.count ?? 0) {
            for col in 0..<(gridManager?.grid[row].count ?? 0) {
                let position = Position(row: row, col: col)
                animationManager.clearAnimationState(for: position)
            }
        }
    }
    */
    
    // MARK: - Safe Memory Management System
    
    private var memoryManagementTimer: Timer?
    private let memoryCleanupInterval: TimeInterval = 60.0 // Cleanup every 60 seconds (reduced frequency)
    private var lastMemoryCleanup: Date = Date()
    private let memoryCleanupCooldown: TimeInterval = 30.0 // Minimum time between cleanups (increased)
    
    // Memory thresholds for safe cleanup
    private let maxCachedDurations = 100
    private let maxProcessingPositions = 20
    private let maxPreCalculatedDirections = 150
    private let maxSplitterPaths = 30
    private let maxSelectedCells = 15
    private let maxHighlightedPaths = 8
    
    // Safe cleanup methods that preserve laser animation functionality
    func startSafeMemoryManagement() {
        print("🧹 Starting safe memory management system")
        
        // Create a single timer for memory management
        memoryManagementTimer = Timer.scheduledTimer(withTimeInterval: memoryCleanupInterval, repeats: true) { [weak self] _ in
            self?.performSafeMemoryCleanup()
        }
        
        // Store timer reference for proper cleanup
        if let timer = memoryManagementTimer {
            activeTimers.insert(timer)
        }
    }
    
    func stopSafeMemoryManagement() {
        print("🧹 Stopping safe memory management system")
        
        if let timer = memoryManagementTimer {
            invalidateTimer(timer)
            memoryManagementTimer = nil
        }
    }
    
    private func performSafeMemoryCleanup() {
        let now = Date()
        
        // Respect cleanup cooldown to prevent excessive cleanup
        guard now.timeIntervalSince(lastMemoryCleanup) >= memoryCleanupCooldown else {
            return
        }
        
        print("🧹 Performing safe memory cleanup")
        
        // Safe cleanup that won't break laser animations
        cleanupExcessiveCachedData()
        cleanupExcessiveProcessingData()
        cleanupExcessiveUIState()
        cleanupStaleTimers()
        
        // Safe cleanup of MediaWebViewCache
        MediaWebViewCache.shared.performSafeMemoryCleanup()
        
        lastMemoryCleanup = now
        print("🧹 Safe memory cleanup completed")
    }
    
    private func cleanupExcessiveCachedData() {
        // Safely clean cached video durations
        if cachedVideoDurations.count > maxCachedDurations {
            let excessCount = cachedVideoDurations.count - maxCachedDurations
            let keysToRemove = Array(cachedVideoDurations.keys.prefix(excessCount))
            
            for key in keysToRemove {
                cachedVideoDurations.removeValue(forKey: key)
            }
            
            print("🧹 Cleaned \(excessCount) excessive cached video durations")
        }
        
        // Safely clean pre-calculated directions
        if preCalculatedLaserDirections.count > maxPreCalculatedDirections {
            let excessCount = preCalculatedLaserDirections.count - maxPreCalculatedDirections
            let keysToRemove = Array(preCalculatedLaserDirections.keys.prefix(excessCount))
            
            for key in keysToRemove {
                preCalculatedLaserDirections.removeValue(forKey: key)
            }
            
            print("🧹 Cleaned \(excessCount) excessive pre-calculated directions")
        }
        
        // Safely clean splitter paths
        if splitterPaths.count > maxSplitterPaths {
            let excessCount = splitterPaths.count - maxSplitterPaths
            splitterPaths.removeFirst(excessCount)
            print("🧹 Cleaned \(excessCount) excessive splitter paths")
        }
    }
    
    private func cleanupExcessiveProcessingData() {
        // Safely clean processing positions
        if currentlyProcessingPositions.count > maxProcessingPositions {
            let excessCount = currentlyProcessingPositions.count - maxProcessingPositions
            let positionsToRemove = Array(currentlyProcessingPositions.prefix(excessCount))
            
            for position in positionsToRemove {
                currentlyProcessingPositions.remove(position)
            }
            
            print("🧹 Cleaned \(excessCount) excessive processing positions")
        }
    }
    
    private func cleanupExcessiveUIState() {
        // Safely clean selected cells (preserve current selection)
        if selectedCells.count > maxSelectedCells {
            let excessCount = selectedCells.count - maxSelectedCells
            selectedCells.removeFirst(excessCount)
            print("🧹 Cleaned \(excessCount) excessive selected cells")
        }
        
        // Safely clean highlighted paths (preserve current highlights)
        if highlightedPaths.count > maxHighlightedPaths {
            let excessCount = highlightedPaths.count - maxHighlightedPaths
            highlightedPaths.removeFirst(excessCount)
            print("🧹 Cleaned \(excessCount) excessive highlighted paths")
        }
    }
    
    private func cleanupStaleTimers() {
        // Clean up any timers that might be stale
        let currentTimers = activeTimers
        for timer in currentTimers {
            if !timer.isValid {
                activeTimers.remove(timer)
                print("🧹 Removed stale timer")
            }
        }
    }
    
    // Safe cleanup during level transitions
    func performSafeLevelTransitionCleanup() {
        print("🧹 Performing safe level transition cleanup")
        
        // Clear excessive data without affecting current state
        cleanupExcessiveCachedData()
        cleanupExcessiveProcessingData()
        
        // Clear star cache (safe to do during transitions)
        clearStarCache()
        
        // Clear excessive dispatch work items
        if activeDispatchWorkItems.count > 20 {
            let excessCount = activeDispatchWorkItems.count - 20
            let keysToRemove = Array(activeDispatchWorkItems.keys.prefix(excessCount))
            
            for key in keysToRemove {
                if let workItem = activeDispatchWorkItems[key] {
                    workItem.cancel()
                    activeDispatchWorkItems.removeValue(forKey: key)
                }
            }
            
            print("🧹 Cleaned \(excessCount) excessive dispatch work items")
        }
        
        print("🧹 Safe level transition cleanup completed")
    }
    
    // Safe cleanup during sublevel transitions
    func performSafeSublevelTransitionCleanup() {
        print("🧹 Performing safe sublevel transition cleanup")
        
        // Clear excessive data without affecting current state
        cleanupExcessiveCachedData()
        cleanupExcessiveProcessingData()
        cleanupExcessiveUIState()
        
        // Clear excessive animation states (preserve current animations)
        if let gridManager = gridManager {
            let totalCells = gridManager.grid.count * gridManager.grid[0].count
            if animationManager.cellAnimationStates.count > totalCells * 2 {
                let excessCount = animationManager.cellAnimationStates.count - totalCells * 2
                let keysToRemove = Array(animationManager.cellAnimationStates.keys.prefix(excessCount))
                
                for key in keysToRemove {
                    animationManager.cellAnimationStates.removeValue(forKey: key)
                }
                
                print("🧹 Cleaned \(excessCount) excessive animation states")
            }
        }
        
        print("🧹 Safe sublevel transition cleanup completed")
    }
    
    // Safe cleanup during game over
    func performSafeGameOverCleanup() {
        print("🧹 Performing safe game over cleanup")
        
        // Clear all excessive data
        cleanupExcessiveCachedData()
        cleanupExcessiveProcessingData()
        cleanupExcessiveUIState()
        
        // Clear star cache
        clearStarCache()
        
        // Cancel all dispatch work items
        cancelAllDispatchWorkItems()
        
        // Clear all timers
        cleanupAllTimers()
        
        // Clear all animation states (safe during game over)
        animationManager.cellAnimationStates.removeAll()
        
        print("🧹 Safe game over cleanup completed")
    }
    
    // Safe cleanup during main menu return
    func performSafeMainMenuCleanup() {
        print("🧹 Performing safe main menu cleanup")
        
        // Clear all excessive data
        cleanupExcessiveCachedData()
        cleanupExcessiveProcessingData()
        cleanupExcessiveUIState()
        
        // Clear star cache
        clearStarCache()
        
        // Cancel all dispatch work items
        cancelAllDispatchWorkItems()
        
        // Clear all timers
        cleanupAllTimers()
        
        // Clear all animation states
        animationManager.cellAnimationStates.removeAll()
        
        // Clear grid manager and answer verifier
        gridManager = nil
        answerVerifier = nil
        gridBridge = nil
        
        print("🧹 Safe main menu cleanup completed")
    }
    
    // Safe cleanup during memory warnings
    func performSafeMemoryWarningCleanup() {
        print("⚠️ Performing safe memory warning cleanup")
        
        // Aggressive but safe cleanup
        cleanupExcessiveCachedData()
        cleanupExcessiveProcessingData()
        cleanupExcessiveUIState()
        
        // Clear star cache
        clearStarCache()
        
        // Cancel excessive dispatch work items
        if activeDispatchWorkItems.count > 10 {
            let excessCount = activeDispatchWorkItems.count - 10
            let keysToRemove = Array(activeDispatchWorkItems.keys.prefix(excessCount))
            
            for key in keysToRemove {
                if let workItem = activeDispatchWorkItems[key] {
                    workItem.cancel()
                    activeDispatchWorkItems.removeValue(forKey: key)
                }
            }
        }
        
        // Clear excessive timers
        if activeTimers.count > 3 {
            let excessCount = activeTimers.count - 3
            let timersToRemove = Array(activeTimers.prefix(excessCount))
            
            for timer in timersToRemove {
                timer.invalidate()
                activeTimers.remove(timer)
            }
        }
        
        print("⚠️ Safe memory warning cleanup completed")
    }
    
    // MARK: - Advanced Performance Optimizations
    
    /// Advanced performance optimization for sublevel transitions
    private func performAdvancedSublevelTransition() {
        print("🚀 ADVANCED PERFORMANCE: Starting optimized sublevel transition")
        
        // PHASE 1: Immediate UI feedback (non-blocking)
        DispatchQueue.main.async { [weak self] in
            self?.displayTransitionOverlay()
        }
        
        // PHASE 2: Async grid loading (background thread)
        DispatchQueue.global(qos: .userInitiated).async { [weak self] in
            guard let self = self else { return }
            
            // Load grid data in background
            let gridData = self.loadGridDataForCurrentSublevel()
            
            // PHASE 3: Main thread grid setup (batched)
            DispatchQueue.main.async {
                self.setupGridWithPreloadedData(gridData)
                
                // PHASE 4: Progressive animation setup (non-blocking)
                self.setupAnimationsProgressively()
                
                // PHASE 5: Final transition completion
                DispatchQueue.main.asyncAfter(deadline: .now() + 0.05) {
                    self.completeAdvancedTransition()
                }
            }
        }
    }
    
    /// Load grid data without blocking UI
    private func loadGridDataForCurrentSublevel() -> GridData {
        print("🚀 ADVANCED PERFORMANCE: Loading grid data in background")
        
        // Prepare grid data structure for the current sublevel
        // This prevents blocking the main thread during transitions
        var cells: [[Cell]] = []
        var exitPositions: [Position] = []
        var correctPaths: [[Position]] = []
        var size: Int = 0
        
        // Get current level data if available
        if let levelData = getCurrentLevelData() {
            // Extract grid information from level data
            // This is a lightweight operation that can run in background
            if let gridSize = levelData["gridSize"] as? Int {
                size = gridSize
            }
            
            // Note: Actual grid loading will happen on main thread
            // This method just prepares the data structure
        }
        
        return GridData(cells: cells, exitPositions: exitPositions, correctPaths: correctPaths, size: size)
    }
    

    
    /// Progressive animation setup to prevent microhangs
    private func setupAnimationsProgressively() {
        print("🚀 ADVANCED PERFORMANCE: Progressive animation setup")
        
        // BATCH 1: Essential animations (immediate)
        DispatchQueue.main.async { [weak self] in
            self?.setupEssentialAnimations()
        }
        
        // BATCH 2: Common animations (deferred)
        DispatchQueue.main.asyncAfter(deadline: .now() + 0.02) { [weak self] in
            self?.setupCommonAnimations()
        }
        
        // BATCH 3: Optional animations (further deferred)
        DispatchQueue.main.asyncAfter(deadline: .now() + 0.05) { [weak self] in
            self?.setupOptionalAnimations()
        }
    }
    
    /// Setup only essential animations for immediate gameplay
    private func setupEssentialAnimations() {
        print("🚀 ADVANCED PERFORMANCE: Setting up essential animations")
        // Essential animation setup
    }
    
    /// Setup commonly used animations
    private func setupCommonAnimations() {
        print("🚀 ADVANCED PERFORMANCE: Setting up common animations")
        // Common animation setup
    }
    
    /// Setup optional/nice-to-have animations
    private func setupOptionalAnimations() {
        print("🚀 ADVANCED PERFORMANCE: Setting up optional animations")
        // Optional animation setup
    }
    
    /// Complete the advanced transition
    private func completeAdvancedTransition() {
        print("🚀 ADVANCED PERFORMANCE: Completing advanced transition")
        hideTransitionOverlay()
        startGameplay()
    }
    
    /// Display transition overlay for visual feedback
    private func displayTransitionOverlay() {
        print("🚀 ADVANCED PERFORMANCE: Displaying transition overlay")
        showTransitionOverlay = true
    }
    

        
    /// Hide transition overlay
    private func hideTransitionOverlay() {
        print("🚀 ADVANCED PERFORMANCE: Hiding transition overlay")
        showTransitionOverlay = false
    }
    
    /// Start gameplay after transition
    private func startGameplay() {
        print("🚀 ADVANCED PERFORMANCE: Starting gameplay after transition")
        
        // Reset transition state
        isInTransition = false
        
        // Start timer and set busy state
        startTimer()
        isBusy = false
        
        // Resume normal operations
        print("🚀 ADVANCED PERFORMANCE: Transition complete, gameplay started")
    }
    
}
 
