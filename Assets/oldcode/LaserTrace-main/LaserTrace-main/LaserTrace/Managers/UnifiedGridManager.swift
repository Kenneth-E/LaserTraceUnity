import SwiftUI
import Foundation

class UnifiedGridManager {
    var grid: [[Cell]]
    var exitPositions: [Position] = []
    var size: Int?
    var gridBridge: GridBridge?
    var orderedPositions: [Position]?
    var correctPaths: [[Position]] = []
    
    // Cell type constants
    static let EMPTY = 0
    static let ENTRY = 1
    static let EXIT = 2
    static let INBALLPATH = 3
    static let BUMPER = 4
    static let TUNNEL = 5
    static let TELEPORTER = 6
    static let ACTIVATEDBUMPER = 7
    static let DIRECTIONALBUMPER = 8
    static let ROTATORBUTTON = 9
    static let SPLITTER = 10
    static let WALL = 11
    
    init(grid: [[Cell]]) {
        self.grid = grid
    }
    
    func reset() {
        self.grid = []
        self.exitPositions = []
        self.size = nil
        self.gridBridge = nil
        self.orderedPositions = nil
        self.correctPaths = []
        print("DEBUG: UnifiedGridManager reset - cleared all data")
    }
    
    init(size: Int32, minObjects: Int32, maxObjects: Int32, objectTypes: [Int]) {
        self.grid = []
        self.gridBridge = GridBridge(size: size, minObjects: minObjects, maxObjects: maxObjects, objectTypes: objectTypes)
        // Convert Position to Position
        self.orderedPositions = gridBridge?.getOrderedPositions().map { pos in
            Position(row: pos.0.row, col: pos.0.col)
        }
        generateGrid()
    }
    
    private func generateGrid() {
        guard let gridBridge = gridBridge else { return }
        gridBridge.generateGrid()
        
        // Convert the generated grid to our unified format
        var newGrid: [[Cell]] = []
        for row in 0..<5 { // GridBridge uses a fixed size of 5
            var rowCells: [Cell] = []
            for col in 0..<5 {
                let type = Int(gridBridge.getCellType(row: Int32(row), col: Int32(col)))
                let orientation = gridBridge.getCellOrientation(row: Int32(row), col: Int32(col))
                let originalOrientation = gridBridge.getCellOriginalOrientation(row: Int32(row), col: Int32(col))
                rowCells.append(Cell(type: type, orientation: orientation, originalOrientation: originalOrientation, teleporterIndex: 0))
            }
            newGrid.append(rowCells)
        }
        self.grid = newGrid
    }
    
    private func loadManualGrid(from json: [String: Any]) {
        print("DEBUG: Starting manual grid load")
        
        guard let gridData = json["grid"] as? [[String]],
              let cellTypes = json["cellTypes"] as? [String: Any] else {
            print("DEBUG: Failed to get grid data or cell types")
            return
        }
        
        print("DEBUG: Grid data size: \(gridData.count)x\(gridData[0].count)")
        
        // Create the grid
        var newGrid: [[Cell]] = []
        for row in gridData {
            var gridRow: [Cell] = []
            for cellType in row {
                var type = 0
                var orientation: GridOrientation? = GridOrientation.none
                let teleporterIndex = 0
                
                if let typeInfo = cellTypes[cellType] as? [Int] {
                    type = Int(typeInfo[0])
                    orientation = GridOrientation(rawValue: Int(typeInfo[1])) ?? GridOrientation.none
                
                    // Handle complex types (bumper, tunnel, etc.)
                    if let orientationStr = cellType.split(separator: ":").last {
                        if let typeData = cellTypes[String(orientationStr)] as? [Int] {
                            type = Int(typeData[0])
                            // Map the orientation value from the JSON to the correct GridOrientation
                            switch String(orientationStr) {
                            case "horizontal": orientation = .horizontal
                            case "vertical": orientation = .vertical
                            case "upRight": orientation = .upRight
                            case "upLeft": orientation = .upLeft
                            case "downRight": orientation = .downRight
                            case "downLeft": orientation = .downLeft
                            default: orientation = GridOrientation.none
                            }
                        }
                    }
                }
                
                let cell = Cell(type: type, orientation: orientation, originalOrientation: orientation, teleporterIndex: teleporterIndex)
                gridRow.append(cell)
            }
            newGrid.append(gridRow)
        }
        
        // Store exit positions and paths
        if let exitPos = json["exitPositions"] as? [[String: Int]] {
            self.exitPositions = exitPos.map { pos in
                Position(row: pos["row"] ?? 0, col: pos["col"] ?? 0)
            }
        }
        
        if let pathData = json["paths"] as? [[[String: Int]]] {
            self.correctPaths = pathData.map { path in
                path.map { pos in
                    Position(row: pos["row"] ?? 0, col: pos["col"] ?? 0)
                }
            }
        }
        
        print("DEBUG: Created grid with size: \(newGrid.count)x\(newGrid[0].count)")
        print("DEBUG: Exit positions: \(exitPositions.map { "\($0.row), \($0.col)" })")
        print("DEBUG: Paths: \(correctPaths.map { path in path.map { "\($0.row), \($0.col)" } })")
        
        self.grid = newGrid
        self.gridBridge = GridBridge()
    }
    
    func findPaths() -> [[Position]] {
        // Return all correct paths
        return correctPaths
    }
    
    func isCorrect(selectedPos: Position) -> Bool {
        // Check if the selected position is any of the exit positions
        if exitPositions.contains(where: { $0.row == selectedPos.row && $0.col == selectedPos.col }) {
            return true
        }
        
        // Check if the selected position is on any of the correct paths
        return correctPaths.contains { path in
            path.contains { pathPos in
                pathPos.row == selectedPos.row && pathPos.col == selectedPos.col
            }
        }
    }
    
    // MARK: - Grid Access
    func cell(at row: Int, col: Int) -> Cell? {
        guard row >= 0, row < grid.count,
              col >= 0, col < grid[row].count else {
            return nil
        }
        return grid[row][col]
    }
    
    func isEdgeCell(row: Int, col: Int) -> Bool {
        let isTopEdge = row == 0
        let isBottomEdge = row == grid.count - 1
        let isLeftEdge = col == 0
        let isRightEdge = col == grid[row].count - 1
        return isTopEdge || isBottomEdge || isLeftEdge || isRightEdge
    }
    
    func isCornerCell(row: Int, col: Int) -> Bool {
        let isTopLeftCorner = row == 0 && col == 0
        let isTopRightCorner = row == 0 && col == grid[row].count - 1
        let isBottomLeftCorner = row == grid.count - 1 && col == 0
        let isBottomRightCorner = row == grid.count - 1 && col == grid[row].count - 1
        return isTopLeftCorner || isTopRightCorner || isBottomLeftCorner || isBottomRightCorner
    }
    
    // MARK: - Cell Type Conversion
    func cellType(from gridCellType: Int, orientation: Int) -> CellType {
        return CellType(from: gridCellType, orientation: orientation)
    }
    
    // MARK: - Cell Type Definition
    struct CellType {
        let type: Int
        let orientation: Int
        
        init(from gridCellType: Int, orientation: Int) {
            self.type = gridCellType
            self.orientation = orientation
        }
        
        var symbol: String {
            switch type {
            case 0: return " "  // empty
            case 1: return "S"  // entry
            case 2: return " "  // exit
            case 3: return " "  // in-ball path
            case 4:  // bumper
                switch orientation {
                case 0: return "╲"  // downRight
                case 1: return "╱"  // upRight
                default: return " "
                }
            case 5:  // tunnel
                switch orientation {
                case 2: return "││"  // vertical
                case 3: return "="   // horizontal
                default: return " "
                }
            case 6: return "a"  // teleporter (using first letter as default)
            case 7:  // activated bumper
                switch orientation {
                case 0: return "⧅"  // downRight
                case 1: return "⧄"  // upRight
                default: return " "
                }
            case 8:  // directional bumper
                switch orientation {
                case 4: return "◹"  // topRight
                case 5: return "◸"  // topLeft
                case 6: return "◿"  // bottomRight
                case 7: return "◺"  // bottomLeft
                default: return " "
                }
            default: return " "  // treat all other types (including path positions) as empty
            }
        }
        
        var color: Color {
            switch type {
            case 0: return .gray
            case 1: return .green
            case 2: return .gray
            case 4: return .blue
            case 5: return .purple
            case 6: return .pink
            case 7: return .cyan
            case 8: return .yellow
            default: return .gray
            }
        }
    }
    
    func isValidMove(at position: Position) -> Bool {
        // Check if the position is on any of the correct paths
        return correctPaths.contains { path in
            path.contains { pathPos in
                pathPos.row == position.row && pathPos.col == position.col
            }
        }
    }
    
    func updateCellActivation(at row: Int, col: Int) {
        guard row >= 0 && row < grid.count && col >= 0 && col < grid[0].count else { return }
        let cell = grid[row][col]
        if cell.type == 7 {  // Activated bumper type
            // Create a new cell instance with updated activation state
            let newCell = Cell(
                type: cell.type,
                orientation: cell.orientation,
                originalOrientation: cell.originalOrientation,
                teleporterIndex: cell.teleporterIndex,
                hasBeenActivated: true
            )
            
            // Create a new grid with the updated cell
            var newGrid = grid
            newGrid[row][col] = newCell
            
            // Update the entire grid to force UI refresh
            self.grid = newGrid
        }
    }
    
    // Helper function to create a new cell while preserving activation state
    private func createCell(type: CellType, orientation: GridOrientation?, originalOrientation: GridOrientation?, teleporterIndex: Int?, hasBeenActivated: Bool) -> Cell {
        return Cell(
            type: type.type,
            orientation: orientation,
            originalOrientation: originalOrientation,
            teleporterIndex: teleporterIndex,
            hasBeenActivated: hasBeenActivated
        )
    }
    
    func cleanup() {
        grid.removeAll()
        exitPositions.removeAll()
        correctPaths.removeAll()
        orderedPositions = nil
        gridBridge = nil
        size = nil
        print("DEBUG: Cleaned up UnifiedGridManager")
    }
    
    deinit {
        cleanup()
    }
    
    // MARK: - Async Grid Loading Optimization
    
    /// Load grid data asynchronously to prevent main thread blocking
    func loadGridDataAsync(for sublevel: Int, completion: @escaping (GridData?) -> Void) {
        print("🚀 ASYNC GRID: Starting async grid loading for sublevel \(sublevel)")
        
        // Load grid data on background thread
        DispatchQueue.global(qos: .userInitiated).async { [weak self] in
            guard let self = self else {
                DispatchQueue.main.async {
                    completion(nil)
                }
                return
            }
            
            // Simulate grid data loading
            let gridData = self.loadGridDataForSublevel(sublevel)
            
            // Return result on main thread
            DispatchQueue.main.async {
                completion(gridData)
            }
        }
    }
    
    /// Load grid data for specific sublevel
    private func loadGridDataForSublevel(_ sublevel: Int) -> GridData {
        print("🚀 ASYNC GRID: Loading grid data for sublevel \(sublevel)")
        
        // Return current grid data if available
        // In real implementation, this would load from JSON or other source
        return GridData(
            cells: self.grid,
            exitPositions: self.exitPositions,
            correctPaths: self.correctPaths,
            size: self.grid.count
        )
    }
    
    /// Batch load multiple grid cells to reduce overhead
    func batchLoadGridCells(_ cells: [Cell], completion: @escaping () -> Void) {
        print("🚀 ASYNC GRID: Batch loading \(cells.count) grid cells")
        
        let batchSize = 5
        var currentIndex = 0
        
        func processNextBatch() {
            let endIndex = min(currentIndex + batchSize, cells.count)
            let batch = Array(cells[currentIndex..<endIndex])
            
            // Process batch
            for cell in batch {
                self.processGridCell(cell)
            }
            
            currentIndex = endIndex
            
            if currentIndex < cells.count {
                // Process next batch with small delay
                DispatchQueue.main.asyncAfter(deadline: .now() + 0.001) {
                    processNextBatch()
                }
            } else {
                // All batches processed
                DispatchQueue.main.async {
                    completion()
                }
            }
        }
        
        // Start processing batches
        processNextBatch()
    }
    
    /// Process individual grid cell
    private func processGridCell(_ cell: Cell) {
        // Process grid cell logic here
        print("🚀 ASYNC GRID: Processing cell type \(cell.type)")
    }
    
} 
 
