import Foundation

// MARK: - Video Name Mapper
class VideoNameMapper {
    static let shared = VideoNameMapper()
    
    private init() {}
    
    // MARK: - Idle Video Name Mapping
    func getIdleVideoName(for cell: Cell) -> String? {
        switch cell.type {
        case UnifiedGridManager.EMPTY, UnifiedGridManager.INBALLPATH:
            return nil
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
                let color = colors[min(Int(index), colors.count - 1)]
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
    
    // MARK: - Laser Video Name Mapping
    func getLaserVideoName(for cell: Cell) -> String? {
        switch cell.type {
        case UnifiedGridManager.EMPTY:
            return "(6)Grid_Cell_Center_Laser"
        case UnifiedGridManager.INBALLPATH:
            return "(6)Grid_Cell_Center_Laser"
        case UnifiedGridManager.ENTRY:
            return "(6)Grid_Cell_Start_Laser"
        case UnifiedGridManager.EXIT:
            return "(6)Grid_Cell_Edge_Laser"
        case UnifiedGridManager.BUMPER:
            return "(6)Bumper_Laser"
        case UnifiedGridManager.TUNNEL:
            return nil // Don't select animation during preloading
        case UnifiedGridManager.TELEPORTER:
            return "(6)Teleporter_Laser_In"
        case UnifiedGridManager.ACTIVATEDBUMPER:
            return cell.hasBeenActivated ? "(6)Activated_Bumper_Laser_(Active)" : "(6)Activated_Bumper_1_Laser(Pass)"
        case UnifiedGridManager.DIRECTIONALBUMPER:
            return nil // Don't select animation during preloading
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
    
    // MARK: - Object Type Mapping
    func getObjectTypeFromVideoName(_ mediaName: String) -> Int? {
        if mediaName.contains("Bumper_Idle") || mediaName.contains("Bumper_Laser") {
            return UnifiedGridManager.BUMPER
        } else if mediaName.contains("Tunnel_Idle") || mediaName.contains("Tunnel_Laser") {
            return UnifiedGridManager.TUNNEL
        } else if mediaName.contains("Grid_Cell_Start_Idle") || mediaName.contains("Grid_Cell_Start_Laser") {
            return UnifiedGridManager.ENTRY
        } else if mediaName.contains("Rotator_Idle") || mediaName.contains("Rotator_Laser") {
            return UnifiedGridManager.ROTATORBUTTON
        } else if mediaName.contains("Splitter_Idle") || mediaName.contains("Splitter_Laser") {
            return UnifiedGridManager.SPLITTER
        } else if mediaName.contains("Block_Idle") || mediaName.contains("Block_Laser") {
            return UnifiedGridManager.WALL
        } else if mediaName.contains("Directional_Bumper_Idle") || mediaName.contains("Directional_Bumper_Laser") {
            return UnifiedGridManager.DIRECTIONALBUMPER
        } else if mediaName.contains("Activated_Bumper") {
            return UnifiedGridManager.ACTIVATEDBUMPER
        } else if mediaName.contains("Teleporter") {
            return UnifiedGridManager.TELEPORTER
        }
        return nil
    }
}

// MARK: - Grid Validation
class GridValidator {
    static let shared = GridValidator()
    
    private init() {}
    
    func isVideoValidForCurrentGrid(_ mediaName: String, currentViewModel: UnifiedGameViewModel?) -> Bool {
        let isLaserAnimation = mediaName.contains("Laser") || mediaName.contains("laser")
        if isLaserAnimation {
            return true
        }
        
        let navigationCoordinator = NavigationCoordinator.shared
        guard navigationCoordinator.currentView == .game else {
            return true
        }
        
        guard let viewModel = currentViewModel,
              let gridManager = viewModel.gridManager else {
            return true
        }
        
        let objectType = VideoNameMapper.shared.getObjectTypeFromVideoName(mediaName)
        if objectType == nil {
            return true
        }
        
        let hasObjectType = gridHasObjectType(gridManager, objectType!)
        if !hasObjectType {
            print("DEBUG: Video \(mediaName) corresponds to object type \(objectType!) which is not in current grid")
            return false
        }
        
        return true
    }
    
    private func gridHasObjectType(_ gridManager: UnifiedGridManager, _ objectType: Int) -> Bool {
        for row in 0..<gridManager.grid.count {
            for col in 0..<gridManager.grid[row].count {
                if gridManager.grid[row][col].type == objectType {
                    return true
                }
            }
        }
        return false
    }
} 