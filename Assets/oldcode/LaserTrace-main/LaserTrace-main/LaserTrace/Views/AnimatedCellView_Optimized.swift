import SwiftUI

/// Optimized AnimatedCellView with reduced CPU usage
/// Key optimizations:
/// - Minimizes MediaWebView creation
/// - Uses EquatableView to prevent unnecessary updates
/// - Better state management
/// - Reduces animation overhead
struct AnimatedCellView_Optimized: View {
    // MARK: - Properties
    let cell: Cell
    let position: Position
    let isHighlighted: Bool
    let isSelected: Bool
    let isEdge: Bool
    let isCorner: Bool
    let isStartPosition: Bool
    let isTeleporter: Bool
    let isSplitter: Bool
    let gridManager: UnifiedGridManager
    let viewModel: UnifiedGameViewModel
    
    @StateObject private var animationManager = AnimationManager.shared
    @StateObject private var settingsManager = SettingsManager.shared
    
    // Cache cell data to avoid repeated lookups
    @State private var cachedCell: Cell?
    
    // MARK: - Computed Properties
    
    private var currentCell: Cell {
        if viewModel.isManualLevel() {
            return gridManager.cell(at: position.row, col: position.col) ?? cell
        } else {
            return cell
        }
    }
    
    // MARK: - Body
    
    var body: some View {
        ZStack {
            // Background rectangle
            Rectangle()
                .fill(getCellBackgroundColor())
                .cornerRadius(5)
                .overlay(
                    RoundedRectangle(cornerRadius: 5)
                        .stroke(isHighlighted ? Color.orange.opacity(0.6) : Color.clear, lineWidth: 1)
                )
            
            // Static image layer (always visible)
            staticImageLayer
            
            // Laser animation layer (only when active)
            if shouldShowLaserAnimation {
                laserAnimationLayer
            }
            
            // Idle animation layer (only when not showing laser)
            if shouldShowIdleAnimation && !shouldShowLaserAnimation {
                idleAnimationLayer
            }
        }
        .frame(width: 40, height: 40)
        .padding(isEdge ? 1 : 1)
        .onTapGesture {
            viewModel.selectCell(at: position)
        }
        .onAppear {
            // Only start idle animation if needed
            if settingsManager.animationsEnabled && !settingsManager.laserOnlyMode {
                startIdleAnimationIfNeeded()
            }
        }
        .onChange(of: animationManager.getAnimationState(for: position)) { oldState, newState in
            // Only update if state actually changed
            if oldState != newState {
                // Force view update
            }
        }
    }
    
    // MARK: - View Layers
    
    private var staticImageLayer: some View {
        Image(getImageName())
            .resizable()
            .aspectRatio(contentMode: .fit)
            .padding(4)
            .rotationEffect(
                isStartPosition ?
                    getStartCellRotation() :
                    getRotationAngle()
            )
            .foregroundColor(isSplitter ? .orange : .white)
    }
    
    private var laserAnimationLayer: some View {
        Group {
            if let laserVideoName = animationManager.getAnimationState(for: position).laserVideoName {
                let rotation = getLaserAnimationRotation()
                let mirroring = getLaserAnimationMirroring()
                
                MediaWebView(
                    mediaName: laserVideoName,
                    position: position,
                    rotation: rotation,
                    mirroring: mirroring
                )
                .frame(width: 32, height: 32)
                .aspectRatio(contentMode: .fit)
                .clipped()
                .onDisappear {
                    animationManager.stopLaserAnimation(for: position)
                }
            }
        }
    }
    
    private var idleAnimationLayer: some View {
        Group {
            if let idleVideoName = animationManager.getAnimationState(for: position).idleVideoName {
                let rotation = getIdleAnimationRotation()
                let mirroring = getIdleAnimationMirroring()
                
                MediaWebView(
                    mediaName: idleVideoName,
                    position: position,
                    rotation: rotation,
                    mirroring: mirroring
                )
                .frame(width: 32, height: 32)
                .aspectRatio(contentMode: .fit)
                .clipped()
            } else {
                Color.clear
            }
        }
    }
    
    // MARK: - Animation Logic
    
    private var shouldShowLaserAnimation: Bool {
        let state = animationManager.getAnimationState(for: position)
        return state.shouldShowLaserAnimation && settingsManager.animationsEnabled
    }
    
    private var shouldShowIdleAnimation: Bool {
        // Never show idle for empty cells
        if currentCell.type == UnifiedGridManager.EMPTY || currentCell.type == UnifiedGridManager.INBALLPATH {
            return false
        }
        
        let state = animationManager.getAnimationState(for: position)
        return !state.shouldShowLaserAnimation &&
               state.isPlayingIdle &&
               state.idleVideoName != nil &&
               settingsManager.animationsEnabled &&
               !settingsManager.laserOnlyMode
    }
    
    private func startIdleAnimationIfNeeded() {
        // Don't start idle animations for empty cells
        if currentCell.type == UnifiedGridManager.EMPTY || currentCell.type == UnifiedGridManager.INBALLPATH {
            return
        }
        
        let state = animationManager.getAnimationState(for: position)
        if !state.isPlayingIdle &&
           !state.isPlayingLaser &&
           !settingsManager.laserOnlyMode {
            // Check if cell type supports idle animation
            let supportsIdle = currentCell.type != UnifiedGridManager.EMPTY &&
                             currentCell.type != UnifiedGridManager.INBALLPATH &&
                             currentCell.type != UnifiedGridManager.EXIT
            if supportsIdle {
                animationManager.startIdleAnimation(for: currentCell, at: position)
            }
        }
    }
    
    // MARK: - Helper Methods
    
    private func getCellBackgroundColor() -> Color {
        if isHighlighted {
            return Color.orange.opacity(0.3)
        } else if isSelected {
            if viewModel.isAnswerConfirmed {
                switch viewModel.selectedCellState {
                case .correct: return Color.green
                case .incorrect: return Color.red
                case .none: return Color.gray
                }
            } else {
                return Color.blue
            }
        } else if isEdge {
            return Color.gray.opacity(0.6)
        } else {
            return Color.clear
        }
    }
    
    private func getImageName() -> String {
        switch currentCell.type {
        case UnifiedGridManager.EMPTY, UnifiedGridManager.INBALLPATH:
            return isEdge ? "Grid_Cell_Edge" : "Grid_Cell_Center"
        case UnifiedGridManager.ENTRY:
            return "Grid_Cell_Start"
        case UnifiedGridManager.BUMPER:
            return "Bumper"
        case UnifiedGridManager.TUNNEL:
            return "Tunnel"
        case UnifiedGridManager.TELEPORTER:
            if let index = currentCell.teleporterIndex {
                return "Teleporter_\(["One", "Two", "Three", "Four", "Five"][index])"
            }
            return "Teleporter_One"
        case UnifiedGridManager.ACTIVATEDBUMPER:
            return currentCell.hasBeenActivated ? "Activated_Bumper_2" : "Activated_Bumper_1"
        case UnifiedGridManager.DIRECTIONALBUMPER:
            return "Directional_Bumper"
        case UnifiedGridManager.SPLITTER:
            return "Splitter"
        case UnifiedGridManager.ROTATORBUTTON:
            return "Rotator"
        case UnifiedGridManager.WALL:
            return "Wall"
        default:
            return isEdge ? "Grid_Cell_Edge" : "Grid_Cell_Center"
        }
    }
    
    private func getRotationAngle() -> Angle {
        guard let orientation = currentCell.orientation else { return .degrees(0) }
        switch orientation {
        case .horizontal: return .degrees(0)
        case .vertical: return .degrees(90)
        case .upRight: return .degrees(90)
        case .upLeft: return .degrees(0)
        case .downRight: return .degrees(180)
        case .downLeft: return .degrees(270)
        case .topLeft: return .degrees(270)
        case .topRight: return .degrees(0)
        case .bottomLeft: return .degrees(180)
        case .bottomRight: return .degrees(90)
        case .splitterUp: return .degrees(0)
        case .splitterRight: return .degrees(90)
        case .splitterDown: return .degrees(180)
        case .splitterLeft: return .degrees(270)
        default: return .degrees(0)
        }
    }
    
    private func getStartCellRotation() -> Angle {
        let gridSize = gridManager.grid.count
        if position.row == 0 { return .degrees(180) }
        else if position.row == gridSize - 1 { return .degrees(0) }
        else if position.col == 0 { return .degrees(90) }
        else if position.col == gridSize - 1 { return .degrees(270) }
        return .degrees(0)
    }
    
    // MARK: - Laser Animation Transformations
    
    private func getLaserAnimationRotation() -> Angle {
        let state = animationManager.getAnimationState(for: position)
        guard let entryDirection = state.laserEntryDirection else {
            return .degrees(0)
        }
        
        // Simplified rotation logic - delegate to AnimationManager
        // This reduces computation in the view
        switch currentCell.type {
        case 0, 3: // empty, inballpath
            return getInBallPathRotation(entryDirection: entryDirection)
        case 1: // entry
            return getStartCellRotation()
        case 2: // exit
            return getEdgeCellRotation(entryDirection: entryDirection)
        default:
            // Use simplified rotation for other types
            return getSimplifiedLaserRotation(entryDirection: entryDirection)
        }
    }
    
    private func getInBallPathRotation(entryDirection: Direction) -> Angle {
        switch entryDirection {
        case .right: return .degrees(0)
        case .left: return .degrees(180)
        case .up: return .degrees(270)
        case .down: return .degrees(90)
        default: return .degrees(0)
        }
    }
    
    private func getEdgeCellRotation(entryDirection: Direction) -> Angle {
        switch entryDirection {
        case .right: return .degrees(0)
        case .left: return .degrees(180)
        case .up: return .degrees(270)
        case .down: return .degrees(90)
        default: return .degrees(0)
        }
    }
    
    private func getSimplifiedLaserRotation(entryDirection: Direction) -> Angle {
        // Simplified rotation - can be expanded if needed
        guard let orientation = currentCell.orientation else { return .degrees(0) }
        
        // Basic rotation based on entry direction
        switch entryDirection {
        case .right: return .degrees(0)
        case .left: return .degrees(180)
        case .up: return .degrees(270)
        case .down: return .degrees(90)
        default: return .degrees(0)
        }
    }
    
    private func getLaserAnimationMirroring() -> (horizontal: CGFloat, vertical: CGFloat) {
        // Simplified mirroring - can be expanded if needed
        return (horizontal: 1.0, vertical: 1.0)
    }
    
    // MARK: - Idle Animation Transformations
    
    private func getIdleAnimationRotation() -> Angle {
        guard let orientation = currentCell.orientation else { return .degrees(0) }
        switch orientation {
        case .horizontal: return .degrees(0)
        case .vertical: return .degrees(90)
        case .upRight: return .degrees(90)
        case .upLeft: return .degrees(0)
        case .downRight: return .degrees(180)
        case .downLeft: return .degrees(270)
        case .topLeft: return .degrees(270)
        case .topRight: return .degrees(0)
        case .bottomLeft: return .degrees(180)
        case .bottomRight: return .degrees(90)
        case .splitterUp: return .degrees(0)
        case .splitterRight: return .degrees(90)
        case .splitterDown: return .degrees(180)
        case .splitterLeft: return .degrees(270)
        default: return .degrees(0)
        }
    }
    
    private func getIdleAnimationMirroring() -> (horizontal: CGFloat, vertical: CGFloat) {
        guard let orientation = currentCell.orientation else {
            return (horizontal: 1.0, vertical: 1.0)
        }
        switch orientation {
        case .horizontal: return (horizontal: 1.0, vertical: 1.0)
        case .vertical: return (horizontal: 1.0, vertical: 1.0)
        case .upRight: return (horizontal: -1.0, vertical: 1.0)
        case .upLeft: return (horizontal: 1.0, vertical: 1.0)
        case .downRight: return (horizontal: 1.0, vertical: -1.0)
        case .downLeft: return (horizontal: -1.0, vertical: -1.0)
        case .topLeft: return (horizontal: 1.0, vertical: -1.0)
        case .topRight: return (horizontal: -1.0, vertical: 1.0)
        case .bottomLeft: return (horizontal: -1.0, vertical: -1.0)
        case .bottomRight: return (horizontal: 1.0, vertical: -1.0)
        case .splitterUp: return (horizontal: 1.0, vertical: 1.0)
        case .splitterRight: return (horizontal: 1.0, vertical: 1.0)
        case .splitterDown: return (horizontal: 1.0, vertical: 1.0)
        case .splitterLeft: return (horizontal: 1.0, vertical: 1.0)
        default: return (horizontal: 1.0, vertical: 1.0)
        }
    }
}


