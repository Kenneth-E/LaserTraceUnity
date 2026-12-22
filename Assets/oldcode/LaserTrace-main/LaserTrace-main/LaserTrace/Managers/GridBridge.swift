import Foundation


struct Grid_t {}
typealias Pos = (row: Int, col: Int)
typealias GridCellType = Int

class GridBridge {
    private var grid: UnsafeMutablePointer<Grid_t>?
    private var objectTypes: [GridCellType]
    private var objectTypesBuffer: UnsafeBufferPointer<Int>?
    private var mutableBuffer: UnsafeMutableBufferPointer<Int>?

    init(size: Int32 = 5, minObjects: Int32 = 1, maxObjects: Int32 = 1, objectTypes: [GridCellType] = [4]) {
        // Create a copy of the array to ensure it stays in memory
        let typesCopy = Array(objectTypes)
        // GridBridge Init - objectTypes: \(objectTypes)
        
        // Set the property using the copy
        self.objectTypes = typesCopy
        
        // Create a persistent buffer for the object types
        self.mutableBuffer = UnsafeMutableBufferPointer<Int>.allocate(capacity: typesCopy.count)
        _ = self.mutableBuffer?.initialize(from: typesCopy)
        self.objectTypesBuffer = UnsafeBufferPointer(self.mutableBuffer!)
        
        guard self.objectTypesBuffer != nil else {
            fatalError("Swift: Failed to create buffer for object types.")
        }
        
        // Create a contiguous array of Int32 for C++
        let cppArray = typesCopy.map { Int32($0) }
        cppArray.withUnsafeBufferPointer { buffer in
            grid = Grid_Create(size, minObjects, maxObjects, buffer.baseAddress!, Int32(buffer.count))
        }
        
        guard grid != nil else {
            fatalError("Swift: Failed to create Grid.")
        }
    }

    deinit {
        if let grid = grid {
            Grid_Destroy(grid)
        }
        // Clean up the buffer
        mutableBuffer?.deallocate()
    }

    func generateGrid() {
        guard let grid = grid else { return }
        
        // Create a contiguous array of Int32 for C++
        let cppArray = objectTypes.map { Int32($0) }
        cppArray.withUnsafeBufferPointer { buffer in
            Grid_GenerateGrid(grid, buffer.baseAddress!, Int32(buffer.count))
        }
    }
    
    func configure(size: Int32, minObjects: Int32, maxObjects: Int32, objectTypes: [GridCellType]) {
        // Safely destroy the old grid if it exists
        if let currentGrid = grid {
            Grid_Destroy(currentGrid)
        }
        
        // Clean up old buffer if it exists
        mutableBuffer?.deallocate()
        
        // Create a copy of the array
        let typesCopy = Array(objectTypes)
        
        // Create a new buffer for the object types
        self.mutableBuffer = UnsafeMutableBufferPointer<Int>.allocate(capacity: typesCopy.count)
        _ = self.mutableBuffer?.initialize(from: typesCopy)
        self.objectTypesBuffer = UnsafeBufferPointer(self.mutableBuffer!)
        
        // Create a contiguous array of Int32 for C++
        let cppArray = typesCopy.map { Int32($0) }
        cppArray.withUnsafeBufferPointer { buffer in
            grid = Grid_Create(size, minObjects, maxObjects, buffer.baseAddress!, Int32(buffer.count))
        }
        
        guard grid != nil else {
            fatalError("Swift: Failed to create new Grid during configuration.")
        }
        
        // Update the objectTypes property after successful grid creation
        self.objectTypes = objectTypes
    }


    func getCellType(row: Int32, col: Int32) -> GridCellType {
        guard let grid = grid else { return 0 }
        return GridCellType(Grid_GetCellType(grid, row, col))
    }

    func getCellOrientation(row: Int32, col: Int32) -> GridOrientation {
        guard let grid = grid else { return .none }
        return GridOrientation(rawValue: Int(Grid_GetCellOrientation(grid, row, col))) ?? .none
    }
    
    func getCellOriginalOrientation(row: Int32, col: Int32) -> GridOrientation {
        guard let grid = grid else { return .none }
        return GridOrientation(rawValue: Int(Grid_GetCellOriginalOrientation(grid, row, col))) ?? .none
    }
    
    func getTeleporterIndex(row: Int32, col: Int32) -> Int {
        guard let grid = grid else {
            print("Swift: Grid is not initialized.")
            return -1 // Return a default value indicating an error
        }

        let teleporterIndex = Grid_GetTeleporterIndex(grid, row, col)
        return Int(teleporterIndex)
    }

    func getOrderedPositions() -> [(Position, Position)] {
        guard let grid = grid else { return [] }

        var buffer = [Int32](repeating: 0, count: 400) // Buffer for up to 100 pairs
        let count = Grid_GetOrderedPositions(grid, &buffer, Int32(buffer.count))

        var positions: [(Position, Position)] = []
        for i in 0..<count {
            let primaryRow = Int(buffer[Int(i) * 4])
            let primaryCol = Int(buffer[Int(i) * 4 + 1])
            let secondaryRow = Int(buffer[Int(i) * 4 + 2])
            let secondaryCol = Int(buffer[Int(i) * 4 + 3])
            
            // Only add valid positions (not -1, -1)
            if primaryRow >= 0 && primaryCol >= 0 {
                let primaryPos = Position(row: primaryRow, col: primaryCol)
                let secondaryPos = (secondaryRow >= 0 && secondaryCol >= 0) ?
                    Position(row: secondaryRow, col: secondaryCol) : primaryPos
                positions.append((primaryPos, secondaryPos))
            }
        }

        return positions
    }

    func getSplitPaths() -> [(Position, Position)] {
        guard let grid = grid else {
            print("Swift: Grid is not initialized.")
            return []
        }
        
        var buffer = [Int32](repeating: 0, count: 400) // Buffer for up to 100 pairs
        let count = Grid_GetSplitPaths(grid, &buffer, Int32(buffer.count))
        
        var positions: [(Position, Position)] = []
        for i in 0..<count {
            let primaryRow = Int(buffer[Int(i) * 4])
            let primaryCol = Int(buffer[Int(i) * 4 + 1])
            let secondaryRow = Int(buffer[Int(i) * 4 + 2])
            let secondaryCol = Int(buffer[Int(i) * 4 + 3])
            
            // Only add valid positions (not -1, -1)
            if primaryRow >= 0 && primaryCol >= 0 {
                let primaryPos = Position(row: primaryRow, col: primaryCol)
                let secondaryPos = (secondaryRow >= 0 && secondaryCol >= 0) ?
                    Position(row: secondaryRow, col: secondaryCol) : primaryPos
                positions.append((primaryPos, secondaryPos))
            }
        }
        
        return positions
    }
}


@_silgen_name("Grid_GetTeleporterIndex")
private func Grid_GetTeleporterIndex(_ grid: UnsafeMutablePointer<Grid_t>, _ row: Int32, _ col: Int32) -> Int32

@_silgen_name("Grid_Create")
private func Grid_Create(_ size: Int32, _ minObjects: Int32, _ maxObjects: Int32, _ objectTypes: UnsafePointer<Int32>, _ objectTypesCount: Int32) -> UnsafeMutablePointer<Grid_t>?

@_silgen_name("Grid_Destroy")
private func Grid_Destroy(_ grid: UnsafeMutablePointer<Grid_t>)

@_silgen_name("Grid_GenerateGrid")
private func Grid_GenerateGrid(_ grid: UnsafeMutablePointer<Grid_t>, _ objectTypes: UnsafePointer<Int32>, _ objectTypesCount: Int32)

@_silgen_name("Grid_GetCellType")
private func Grid_GetCellType(_ grid: UnsafeMutablePointer<Grid_t>, _ row: Int32, _ col: Int32) -> Int32

@_silgen_name("Grid_GetCellOrientation")
private func Grid_GetCellOrientation(_ grid: UnsafeMutablePointer<Grid_t>, _ row: Int32, _ col: Int32) -> Int32

@_silgen_name("Grid_GetCellOriginalOrientation")
private func Grid_GetCellOriginalOrientation(_ grid: UnsafeMutablePointer<Grid_t>, _ row: Int32, _ col: Int32) -> Int32

@_silgen_name("Grid_GetOrderedPositions")
private func Grid_GetOrderedPositions(_ grid: UnsafeMutablePointer<Grid_t>, _ buffer: UnsafeMutablePointer<Int32>, _ bufferSize: Int32) -> Int32

@_silgen_name("Grid_GetSplitPaths")
private func Grid_GetSplitPaths(_ grid: UnsafeMutablePointer<Grid_t>, _ buffer: UnsafeMutablePointer<Int32>, _ bufferSize: Int32) -> Int32
