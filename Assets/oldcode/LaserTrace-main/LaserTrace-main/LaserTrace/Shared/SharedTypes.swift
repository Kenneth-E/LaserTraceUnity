import SwiftUI

// MARK: - Grid Types
struct Position: Equatable, Hashable {
    let row: Int
    let col: Int
}
typealias CellType = Int

struct Direction: Equatable, Hashable {
    let rawValue: Int
    let name: String
    
    // Predefined directions
    static let down = Direction(rawValue: 0, name: "down")
    static let up = Direction(rawValue: 1, name: "up")
    static let left = Direction(rawValue: 2, name: "left")
    static let right = Direction(rawValue: 3, name: "right")
}

struct GridOrientation: Equatable {
    let rawValue: Int
    let name: String
    
    // Predefined orientations
    static let downRight = GridOrientation(rawValue: 0, name: "downRight")
    static let upRight = GridOrientation(rawValue: 1, name: "upRight")
    static let vertical = GridOrientation(rawValue: 2, name: "vertical")
    static let horizontal = GridOrientation(rawValue: 3, name: "horizontal")
    static let topRight = GridOrientation(rawValue: 4, name: "topRight")
    static let topLeft = GridOrientation(rawValue: 5, name: "topLeft")
    static let bottomRight = GridOrientation(rawValue: 6, name: "bottomRight")
    static let bottomLeft = GridOrientation(rawValue: 7, name: "bottomLeft")
    static let upLeft = GridOrientation(rawValue: 8, name: "upLeft")
    static let downLeft = GridOrientation(rawValue: 9, name: "downLeft")
    // Splitter orientations
    static let splitterUp = GridOrientation(rawValue: 10, name: "splitterUp")
    static let splitterRight = GridOrientation(rawValue: 11, name: "splitterRight")
    static let splitterDown = GridOrientation(rawValue: 12, name: "splitterDown")
    static let splitterLeft = GridOrientation(rawValue: 13, name: "splitterLeft")
    
    static let none = GridOrientation(rawValue: -1, name: "none")
    
    // All valid orientations
    static let allOrientations: [GridOrientation] = [
        .downRight, .upRight, .vertical, .horizontal,
        .topRight, .topLeft, .bottomRight, .bottomLeft,
        .upLeft, .downLeft, .splitterUp, .splitterRight,
        .splitterDown, .splitterLeft
    ]
    
    // Initialize from raw value
    init?(rawValue: Int) {
        guard let orientation = GridOrientation.allOrientations.first(where: { $0.rawValue == rawValue }) else {
            return nil
        }
        self = orientation
    }
    
    // Initialize with raw value and name (for predefined orientations)
    private init(rawValue: Int, name: String) {
        self.rawValue = rawValue
        self.name = name
    }
    
    // Initialize from Int32
    init?(fromInt32 value: Int32) {
        self.init(rawValue: Int(value))
    }
    
    // Helper method to get orientation from GridBridge
    static func fromGridBridge(_ bridge: GridBridge?, row: Int32, col: Int32) -> GridOrientation? {
        guard let value = bridge?.getCellOrientation(row: row, col: col) else {
            return nil
        }
        return value
    }

}

struct Cell {
    let type: CellType
    let orientation: GridOrientation?
    let originalOrientation: GridOrientation?  // Store the initial orientation
    let teleporterIndex: Int?
    var hasBeenActivated: Bool  // Track if an activated bumper has been interacted with
    
    // Animation state properties
    var isPlayingIdleAnimation: Bool = false
    var isPlayingLaserAnimation: Bool = false
    var lastLaserInteractionTime: Date?
    
    init(type: CellType, orientation: GridOrientation?, originalOrientation: GridOrientation?, teleporterIndex: Int?, hasBeenActivated: Bool = false) {
        self.type = type
        self.orientation = orientation
        self.originalOrientation = originalOrientation
        self.teleporterIndex = teleporterIndex
        self.hasBeenActivated = hasBeenActivated
        self.isPlayingIdleAnimation = false
        self.isPlayingLaserAnimation = false
        self.lastLaserInteractionTime = nil
    }
    
    // Helper method to create a copy of the cell with updated activation state
    func withActivationState(_ activated: Bool) -> Cell {
        return Cell(
            type: self.type,
            orientation: self.orientation,
            originalOrientation: self.originalOrientation,
            teleporterIndex: self.teleporterIndex,
            hasBeenActivated: activated
        )
    }
    
    // Helper method to create a copy with updated animation state
    func withAnimationState(idlePlaying: Bool? = nil, laserPlaying: Bool? = nil, laserTime: Date? = nil) -> Cell {
        var newCell = self
        if let idlePlaying = idlePlaying {
            newCell.isPlayingIdleAnimation = idlePlaying
        }
        if let laserPlaying = laserPlaying {
            newCell.isPlayingLaserAnimation = laserPlaying
        }
        if let laserTime = laserTime {
            newCell.lastLaserInteractionTime = laserTime
        }
        return newCell
    }
}

// MARK: - Grid Data Type for Async Loading
struct GridData {
    // Grid data structure for async loading
    let cells: [[Cell]]
    let exitPositions: [Position]
    let correctPaths: [[Position]]
    let size: Int
    
    init(cells: [[Cell]] = [], exitPositions: [Position] = [], correctPaths: [[Position]] = [], size: Int = 0) {
        self.cells = cells
        self.exitPositions = exitPositions
        self.correctPaths = correctPaths
        self.size = size
    }
}

// MARK: - View Models
protocol GameViewModelProtocol: ObservableObject {
    // MARK: - Basic Properties
    var currentLevelIndex: Int { get set }
    var currentSubLevelIndex: Int { get set }
    var selectedCells: [Position] { get set }
    var selectedCellState: CellState? { get set }
    var isAnswerConfirmed: Bool { get set }
    var highlightedPaths: [[Position]] { get set }
    var startPosition: Position? { get set }
    var isBusy: Bool { get set }
    var timeElapsed: Int { get set }
    var gridManager: UnifiedGridManager? { get set }
    
    // MARK: - Game State Properties
    var score: Int { get set }
    var correctAnswers: Int { get set }
    var incorrectAnswers: Int { get set }
    var isLevelComplete: Bool { get set }
    var highestUnlockedLevel: Int { get set }
    var levelScores: [Int: Int] { get set }
    
    // MARK: - Challenge Mode Properties
    var isChallengeMode: Bool { get set }
    var challengeLevel: Int { get set }
    var timeRemaining: Int { get set }
    var isGameOver: Bool { get set }
    
    // MARK: - Sandbox Mode Properties
    var isSandboxMode: Bool { get set }
    var sandboxGridSize: Int { get set }
    var sandboxMinObjects: Int { get set }
    var sandboxMaxObjects: Int { get set }
    var sandboxObjectTypes: [Int] { get set }
    
    // MARK: - Required Methods
    func startGame()
    func loadCurrentSubLevel()
    func selectCell(at position: Position)
    func cancelSelection()
    func verifyAnswer()
    func endGame()
    func resetGame()
    func getTotalSubLevels() -> Int
    
    // MARK: - Optional Methods
    func startChallengeMode()
    func startSandboxMode()
    func generateSandboxGrid()
    func saveSandboxGrid() -> Bool
    func loadSandboxGrid(filename: String) -> Bool
    func loadSandboxGrids() -> [[String: Any]]
    func getStarsForLevel(_ level: Int) -> Int
    func playLevelAgain()
    func continueToNextLevel()
    func returnToLevelSelect()
    func selectLevel(_ level: Int)
}

// MARK: - Supporting Types
enum CellState {
    case correct
    case incorrect
    
    var description: String {
        switch self {
        case .correct:
            return "correct"
        case .incorrect:
            return "incorrect"
        }
    }
}


