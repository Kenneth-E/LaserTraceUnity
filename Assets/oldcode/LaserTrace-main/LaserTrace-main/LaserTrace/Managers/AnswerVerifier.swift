import Foundation

class AnswerVerifier {
    private var paths: [[Position]] = []
    private var exitPositions: [Position] = []
    
    init(gridManager: UnifiedGridManager) {
        // Get the correct paths and exit positions from the grid manager
        paths = gridManager.findPaths()
        exitPositions = paths.map { $0.last! }
        
        print("DEBUG: AnswerVerifier initialized with \(paths.count) paths")
        for (index, path) in paths.enumerated() {
            print("DEBUG: Path \(index + 1) has \(path.count) positions")
        }
    }
    
    func verifyAnswer(at position: Position) -> Bool {
        // Check if the position matches any of the exit positions
        return exitPositions.contains { $0 == position }
    }
    
    func getFullPaths() -> [[Position]] {
        // Return all correct paths
        return paths
    }
    
    func getExitPositions() -> [Position] {
        // Return all exit positions
        return exitPositions
    }
    
    func cleanup() {
        paths.removeAll()
        exitPositions.removeAll()
        print("DEBUG: Cleaned up AnswerVerifier")
    }
    
    deinit {
        cleanup()
    }
} 
 