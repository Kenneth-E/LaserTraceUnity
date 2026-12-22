import SwiftUI

struct AnimatedCellView: View {
    // MARK: - Properties
    let cell: Cell // Keep for backward compatibility, but prefer gridManager data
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
    
    // Use weak references to prevent retain cycles
    @StateObject private var animationManager = AnimationManager.shared
    @StateObject private var settingsManager = SettingsManager.shared
    
    // MARK: - Computed Properties
    
    // Get the current cell data from gridManager to reflect any rotations
    private var currentCell: Cell {
        // For manual levels, use gridManager data to get updated orientations after rotation
        if viewModel.isManualLevel() {
            let updatedCell = gridManager.cell(at: position.row, col: position.col) ?? cell
            // Debug: Check if we're getting updated orientation
            if updatedCell.orientation != cell.orientation {
                print("DEBUG: Cell at (\(position.row), \(position.col)) orientation updated: \(cell.orientation?.name ?? "nil") → \(updatedCell.orientation?.name ?? "nil")")
            }
            return updatedCell
        } else {
            // For generated levels, use the original cell data (they handle rotation correctly)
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
            
            // Animation layers - Static image always shows behind animations
            staticImageLayer
            
            // Laser animation layer (on top of static image)
            if shouldShowLaserAnimation {
                laserAnimationLayer
            }
            
            // Idle animation layer (on top of static image, but not during laser)
            if shouldShowIdleAnimation && !shouldShowLaserAnimation {
                idleAnimationLayer
            }
            
            // Debug overlays (only shown when enabled in settings)
            if settingsManager.debugOverlaysEnabled {
                debugOverlay
            }
        }
        .frame(width: 40, height: 40)
        .padding(isEdge ? 1 : 1)
        .animation(.easeInOut(duration: 0.3), value: isHighlighted)
        .onTapGesture {
            viewModel.selectCell(at: position)
        }
        .onAppear {
            cleanupEmptyCellAnimations()
        }
        .onChange(of: animationManager.getAnimationState(for: position)) { _, _ in
            // Force view update when animation state changes
        }
    }
    
    // MARK: - View Layers
    
    private var staticImageLayer: some View {
        Group {
            Image(getImageName())
                .resizable()
                .aspectRatio(contentMode: .fit)
                .padding(4)
                .rotationEffect(isStartPosition ?
                                getStartCellRotation() :
                                    getRotationAngle())
                .foregroundColor(isSplitter ? .orange : .white)
        }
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
                    // Clean up when view disappears to prevent memory leaks
                    animationManager.stopLaserAnimation(for: position)
                }
            }
        }
    }
    
    private var idleAnimationLayer: some View {
        Group {
            if let idleVideoName = animationManager.getAnimationState(for: position).idleVideoName {
                VStack {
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
                    .background(settingsManager.debugOverlaysEnabled ? Color.red.opacity(0.3) : Color.clear)
                    
                    // Debug text to show video name (only when debug overlays enabled)
                    if settingsManager.debugOverlaysEnabled {
                        Text(idleVideoName)
                            .font(.system(size: 6))
                            .foregroundColor(.white)
                            .background(Color.black.opacity(0.7))
                    }
                }
            } else {
                Color.clear
            }
        }
    }
    
    private var debugOverlay: some View {
        VStack {
            HStack {
                Spacer()
                VStack(spacing: 2) {
                    // Cell type number
                    Text("\(cell.type)")
                        .font(.system(size: 8))
                        .foregroundColor(.red)
                        .background(Color.white.opacity(0.8))
                    
                    // Animation status
                    let state = animationManager.getAnimationState(for: position)
                    if state.isPlayingLaser {
                        Text("LASER")
                            .font(.system(size: 6))
                            .foregroundColor(.orange)
                            .background(Color.black.opacity(0.8))
                    } else if state.isPlayingIdle && state.idleVideoName != nil {
                        Text("IDLE")
                            .font(.system(size: 6))
                            .foregroundColor(.green)
                            .background(Color.black.opacity(0.8))
                    } else {
                        Text("NONE")
                            .font(.system(size: 6))
                            .foregroundColor(.gray)
                            .background(Color.black.opacity(0.8))
                    }
                }
            }
            Spacer()
        }
    }
    
    // MARK: - Animation Logic
    
    private var shouldShowLaserAnimation: Bool {
        let state = animationManager.getAnimationState(for: position)
        let shouldShow = state.shouldShowLaserAnimation && settingsManager.animationsEnabled
        return shouldShow
    }
    
    private var shouldShowIdleAnimation: Bool {
        let state = animationManager.getAnimationState(for: position)
        // Show idle animation when not showing laser animation and idle animation is playing
        // Empty cells don't have idle animations, so they'll show static image instead
        // Also check if animations are enabled in settings
        // If laser-only mode is enabled, never show idle animations
        let shouldShow = !state.shouldShowLaserAnimation && 
                        state.isPlayingIdle && 
                        state.idleVideoName != nil && 
                        settingsManager.animationsEnabled &&
                        !settingsManager.laserOnlyMode
        
        // Force check: never show idle animations for empty cells
        if currentCell.type == UnifiedGridManager.EMPTY || currentCell.type == UnifiedGridManager.INBALLPATH {
            return false
        }
        
        return shouldShow
    }
    
    private func startIdleAnimationIfNeeded() {
        let state = animationManager.getAnimationState(for: position)
        // Start idle animation if it's not already playing, no laser animation is active, and cell has idle animation
        // Don't start idle animations if laser-only mode is enabled
        if !state.isPlayingIdle && 
           !state.isPlayingLaser && 
           animationManager.getIdleVideoName(for: currentCell) != nil &&
           !settingsManager.laserOnlyMode {
            // Additional check: don't start idle animations for empty cells
            if currentCell.type == UnifiedGridManager.EMPTY || currentCell.type == UnifiedGridManager.INBALLPATH {
                return
            }
            animationManager.startIdleAnimation(for: currentCell, at: position)
        }
        
        // Force cleanup: if this is an empty cell and has idle animation state, clear it
        if (currentCell.type == UnifiedGridManager.EMPTY || currentCell.type == UnifiedGridManager.INBALLPATH) && state.isPlayingIdle {
            var newState = state
            newState.isPlayingIdle = false
            newState.idleVideoName = nil
            animationManager.setAnimationState(newState, for: position)
        }
    }
    
    private func cleanupEmptyCellAnimations() {
        // Force cleanup for empty cells - clear any existing animation state
        if currentCell.type == UnifiedGridManager.EMPTY || currentCell.type == UnifiedGridManager.INBALLPATH {
            var state = animationManager.getAnimationState(for: position)
            if state.isPlayingIdle || state.idleVideoName != nil {
                state.isPlayingIdle = false
                state.idleVideoName = nil
                animationManager.setAnimationState(state, for: position)
            }
        }
    }
    
    // MARK: - Video Selection
    
    private func getLaserVideoName(for cell: Cell, entryDirection: Direction?) -> String? {
        switch currentCell.type {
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
            guard let entryDirection = entryDirection, let orientation = currentCell.orientation else {
                return "(6)Tunnel_Laser_Pass_UPSCALE" // Default fallback
            }
            return getTunnelLaserVideoName(entryDirection: entryDirection, orientation: orientation)
        case UnifiedGridManager.TELEPORTER:
            // TODO: add teleporter laser in and out animations
            return "(6)Teleporter_Laser_In"
        case UnifiedGridManager.ACTIVATEDBUMPER:
            return currentCell.hasBeenActivated ? "(6)Activated_Bumper_Laser_(Active)" : "(6)Activated_Bumper_1_Laser(Pass)"
        case UnifiedGridManager.DIRECTIONALBUMPER:
            // For directional bumpers, we need the entry direction to determine the correct animation
            guard let entryDirection = entryDirection, let orientation = currentCell.orientation else {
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
        
        return isPass ? "(6)Tunnel_Laser_Pass_UPSCALE" : "(6)Tunnel_Laser_Bump"
    }
    
    private func getDirectionalBumperLaserVideoName(entryDirection: Direction, orientation: GridOrientation) -> String {
        // Based on the DirectionMaps.h for DirectionalBumper
        let exitDirection = getDirectionalBumperExitDirection(entryDirection: entryDirection, orientation: orientation)
        
        // If the exit direction is the same as the entry direction, the laser passes through
        let isPass = (entryDirection == exitDirection)
        
        return isPass ? "(6)Directional_Bumper_Laser_(Pass)" : "(6)Directional_Bumper_Laser_(Reflect)"
    }
    
    // MARK: - Exit Direction Calculations
    
    private func getWallExitDirection(entryDirection: Direction, orientation: GridOrientation) -> Direction {
        // Based on the DirectionMaps.h for Wall
        switch entryDirection {
        case .down: return .up
        case .up: return .down
        case .left: return .right
        case .right: return .left
        default:
            return entryDirection
        }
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
    
    private func getBumperExitDirection(entryDirection: Direction, orientation: GridOrientation) -> Direction {
        // Based on the DirectionMaps.h for Bumper
        switch orientation {
        case .downRight:
            switch entryDirection {
            case .right: return .down
            case .left: return .up
            case .up: return .left
            case .down: return .right
            default: return entryDirection
            }
        case .upRight:
            switch entryDirection {
            case .right: return .up
            case .left: return .down
            case .up: return .right
            case .down: return .left
            default: return entryDirection
            }
        default:
            return entryDirection // Default to same direction
        }
    }
    
    private func getDirectionalBumperExitDirection(entryDirection: Direction, orientation: GridOrientation) -> Direction {
        // Based on the DirectionMaps.h for DirectionalBumper
        switch orientation {
        case .bottomRight:
            switch entryDirection {
            case .right: return .up
            case .left: return .left
            case .up: return .up
            case .down: return .left
            default: return entryDirection
            }
        case .topRight:
            switch entryDirection {
            case .right: return .down
            case .left: return .left
            case .up: return .left
            case .down: return .down
            default: return entryDirection
            }
        case .bottomLeft:
            switch entryDirection {
            case .right: return .right
            case .left: return .up
            case .up: return .up
            case .down: return .right
            default: return entryDirection
            }
        case .topLeft:
            switch entryDirection {
            case .right: return .right
            case .left: return .down
            case .up: return .right
            case .down: return .down
            default: return entryDirection
            }
        default:
            return entryDirection // Default to same direction
        }
    }
    
    // MARK: - Rotation and Transformation Logic
    
    private func getLaserAnimationRotation() -> Angle {
        let state = animationManager.getAnimationState(for: position)
        guard let entryDirection = state.laserEntryDirection else {
            return .degrees(0)
        }
        
        // Special cases that don't use the unified rotation logic
        switch currentCell.type {
        case 0: // empty cell - use same rotation as inballpath
            return getInBallPathRotation(entryDirection: entryDirection)
        case 1: // start cell (entry)
            return getStartCellRotation()
        case 2: // exit cell (edge cell)
            return getEdgeCellRotation(entryDirection: entryDirection)
        case 3: // inballpath (empty cell with ball path)
            return getInBallPathRotation(entryDirection: entryDirection)
        default:
            // Use unified rotation logic for all other cell types
            let rotation = getUnifiedLaserRotation(entryDirection: entryDirection)
            return rotation
        }
    }
    
    private func getUnifiedLaserRotation(entryDirection: Direction) -> Angle {
        guard let orientation = currentCell.orientation else {
            return .degrees(0)
        }
        
        // Exhaustive nested switch for all cell types and orientations
        switch currentCell.type {
        case 4: // bumper
            switch orientation {
            case .downRight:
                switch entryDirection {
                case .right: return .degrees(0)   // CORRECT - Right entry, down exit
                case .left: return .degrees(180)  // CORRECT - Left entry, up exit
                case .up: return .degrees(90)     // CORRECT - Up entry, left exit
                case .down: return .degrees(270)  // CORRECT - Down entry, right exit
                default: return .degrees(0)
                }
            case .upRight:
                switch entryDirection {
                case .right: return .degrees(180) // CORRECT - Right entry, up exit
                case .left: return .degrees(0)  // CORRECT - Left entry, down exit
                case .up: return .degrees(270)     // CORRECT - Up entry, left exit
                case .down: return .degrees(270)    // CORRECT - Down entry, right exit
                default: return .degrees(0)
                }
            default:
                return .degrees(0)
            }
            
        case 5: // tunnel
            switch orientation {
            case .horizontal:
                switch entryDirection {
                case .right: return .degrees(0)   // Right entry, right exit (pass)
                case .left: return .degrees(180)  // Left entry, left exit (pass)
                case .up: return .degrees(180)     // Up entry, down exit (bump)
                case .down: return .degrees(0)  // Down entry, up exit (bump)
                default: return .degrees(0)
                }
            case .vertical:
                switch entryDirection {
                case .right: return .degrees(270)  // Right entry, left exit (bump)
                case .left: return .degrees(270)  // Left entry, right exit (bump)
                case .up: return .degrees(90)      // Up entry, up exit (pass)
                case .down: return .degrees(90)  // Down entry, down exit (pass)
                default: return .degrees(0)
                }
            default:
                return .degrees(0)
            }
            
        case 6: // teleporter
            switch entryDirection {
            case .right: return .degrees(0)   // Right entry, right exit
            case .left: return .degrees(180)  // Left entry, left exit
            case .up: return .degrees(270)    // Up entry, up exit
            case .down: return .degrees(90)   // Down entry, down exit
            default: return .degrees(0)
            }
            
        case 7: // activated bumper
            if cell.hasBeenActivated {  // Activated cases
                switch orientation {
                case .downRight:
                    switch entryDirection {
                    case .right: return .degrees(0)   // Right entry, down exit
                    case .left: return .degrees(180)  // Left entry, up exit
                    case .up: return .degrees(270)    // Up entry, left exit
                    case .down: return .degrees(90)   // Down entry, right exit
                    default: return .degrees(0)
                    }
                case .upRight:
                    switch entryDirection {
                    case .right: return .degrees(270) // Right entry, up exit
                    case .left: return .degrees(90)   // Left entry, down exit
                    case .up: return .degrees(180)    // Up entry, left exit
                    case .down: return .degrees(0)    // Down entry, right exit
                    default: return .degrees(0)
                    }
                default:
                    return .degrees(0)
                }
            }
            else {  // Pre-Activation cases
                switch orientation {
                case .downRight:
                    switch entryDirection {
                    case .right: return .degrees(0)   // Right entry, right exit
                    case .left: return .degrees(180)  // Left entry, left exit, CORRECT
                    case .up: return .degrees(90)    // Up entry, up exit, CORRECT
                    case .down: return .degrees(270)   // Down entry, down exit
                    default: return .degrees(0)
                    }
                case .upRight:
                    switch entryDirection {
                    case .right: return .degrees(270) // Right entry, right exit
                    case .left: return .degrees(0)   // Left entry, left exit
                    case .up: return .degrees(90)    // Up entry, up exit, CORRECT
                    case .down: return .degrees(270)    // Down entry, down exit
                    default: return .degrees(0)
                    }
                default:
                    return .degrees(0)
                }
            }
            
        case 8: // directional bumper
            switch orientation {
            case .topLeft:
                switch entryDirection {
                case .right: return .degrees(270) // Right entry, right exit
                case .left: return .degrees(0)   // Left entry, down exit, CORRECT
                case .up: return .degrees(90)    // Up entry, right exit, CORRECT
                case .down: return .degrees(270)    // Down entry, down exit
                default: return .degrees(0)
                }
            case .topRight:
                switch entryDirection {
                case .right: return .degrees(0)   // Right entry, down exit
                case .left: return .degrees(0)  // Left entry, left exit, CORRECT
                case .up: return .degrees(90)    // Up entry, left exit, CORRECT
                case .down: return .degrees(90)   // Down entry, down exit, CORRECT
                default: return .degrees(0)
                }
            case .bottomLeft:
                switch entryDirection {
                case .right: return .degrees(180)  // Right entry, right exit, FIX
                case .left: return .degrees(180)  // Left entry, up exit, CORRECT
                case .up: return .degrees(270)      // Up entry, up exit, CORRECT
                case .down: return .degrees(90)  // Down entry, right exit, CORRECT
                default: return .degrees(0)
                }
            case .bottomRight:
                switch entryDirection {
                case .right: return .degrees(0) // Right entry, up exit
                case .left: return .degrees(180)    // Left entry, right exit
                case .up: return .degrees(90)     // Up entry, down exit
                case .down: return .degrees(270)  // Down entry, left exit
                default: return .degrees(0)
                }
            default:
                return .degrees(0)
            }
            
        case 9: // rotator button
            switch entryDirection {
            case .right: return .degrees(0)   // Right entry, right exit
            case .left: return .degrees(180)  // Left entry, left exit
            case .up: return .degrees(270)    // Up entry, up exit
            case .down: return .degrees(90)   // Down entry, down exit
            default: return .degrees(0)
            }
            
        case 10: // splitter
            switch orientation {
            case .splitterUp:
                return .degrees(0)
            case .splitterDown:
                return .degrees(180)
            case .splitterLeft:
                return .degrees(270)
            case .splitterRight:
                return .degrees(90)
            default:
                return .degrees(0)
            }
            
        case 11: // wall
            switch entryDirection {
            case .right: return .degrees(180) // Right entry, left exit (reflect)
            case .left: return .degrees(0)    // Left entry, right exit (reflect)
            case .up: return .degrees(90)     // Up entry, down exit (reflect)
            case .down: return .degrees(270)  // Down entry, up exit (reflect)
            default: return .degrees(0)
            }
            
        case 12: // triangle bumper
            switch orientation {
            case .topLeft:
                switch entryDirection {
                case .right: return .degrees(270) // Right entry, right exit
                case .left: return .degrees(90)   // Left entry, down exit
                case .up: return .degrees(180)    // Up entry, right exit
                case .down: return .degrees(0)    // Down entry, up exit
                default: return .degrees(0)
                }
            case .topRight:
                switch entryDirection {
                case .right: return .degrees(0)   // Right entry, down exit
                case .left: return .degrees(180)  // Left entry, right exit
                case .up: return .degrees(270)    // Up entry, left exit
                case .down: return .degrees(90)   // Down entry, up exit
                default: return .degrees(0)
                }
            case .bottomLeft:
                switch entryDirection {
                case .right: return .degrees(90)  // Right entry, left exit
                case .left: return .degrees(270)  // Left entry, up exit
                case .up: return .degrees(0)      // Up entry, down exit
                case .down: return .degrees(180)  // Down entry, right exit
                default: return .degrees(0)
                }
            case .bottomRight:
                switch entryDirection {
                case .right: return .degrees(180) // Right entry, up exit
                case .left: return .degrees(0)    // Left entry, right exit
                case .up: return .degrees(90)     // Up entry, down exit
                case .down: return .degrees(270)  // Down entry, left exit
                default: return .degrees(0)
                }
            default:
                return .degrees(0)
            }
            
        default:
            return .degrees(0)
        }
    }
    
    private func getInBallPathRotation(entryDirection: Direction) -> Angle {
        // For inballpath cells, the rotation is based on the entry direction
        // Base animation is left-to-right, so we need to rotate it for other directions
        switch entryDirection {
        case .right:
            return .degrees(0) // No rotation needed - base animation is left-to-right
        case .left:
            return .degrees(180) // Flip horizontally
        case .up:
            return .degrees(270) // Rotate 270 degrees clockwise to make it go bottom-to-top
        case .down:
            return .degrees(90) // Rotate 90 degrees clockwise to make it go top-to-bottom
        default:
            return .degrees(0)
        }
    }
    
    private func getLaserAnimationMirroring() -> (horizontal: CGFloat, vertical: CGFloat) {
        let state = animationManager.getAnimationState(for: position)
        guard let entryDirection = state.laserEntryDirection else {
            return (horizontal: 1.0, vertical: 1.0) // No direction, no mirroring
        }
        
        switch cell.type {
        case 1:     // start cell (entry)
            return (horizontal: 1.0, vertical: 1.0) // No mirroring
        case 2:     // exit cell
            return (horizontal: 1.0, vertical: 1.0) // No mirroring
        case 3:     // inballpath (empty cell with ball path)
            switch entryDirection {
            case .right:
                return (horizontal: 1.0, vertical: 1.0) // No mirroring
            case .left:
                return (horizontal: 1.0, vertical: 1.0)
            case .up:
                return (horizontal: 1.0, vertical: 1.0)
            case .down:
                return (horizontal: 1.0, vertical: 1.0) // No mirroring
            default:
                return (horizontal: 1.0, vertical: 1.0)
            }
            
        case 4:     // bumper
            switch cell.orientation {
            case .downRight:
                switch entryDirection {
                case .right:
                    return (horizontal: 1.0, vertical: 1.0) // CORRECT
                case .left:
                    return (horizontal: 1.0, vertical: 1.0) // CORRECT
                case .up:
                    return (horizontal: 1.0, vertical: -1.0) // CORRECT
                case .down:
                    return (horizontal: 1.0, vertical: -1.0) // CORRECT
                default:
                    return (horizontal: 1.0, vertical: 1.0)
                }
            case .upRight:
                switch entryDirection {
                case .right:
                    return (horizontal: -1.0, vertical: 1.0) // CORRECT
                case .left:
                    return (horizontal: -1.0, vertical: 1.0) // CORRECT
                case .up:
                    return (horizontal: 1.0, vertical: 1.0) // CORRECT
                case .down:
                    return (horizontal: -1.0, vertical: -1.0) // CORRECT
                default:
                    return (horizontal: 1.0, vertical: 1.0)
                }
            default:
                return (horizontal: 1.0, vertical: 1.0)
            }
            
        case 7:     // activated bumper
            if cell.hasBeenActivated {
                switch cell.orientation {
                case .downRight:
                    switch entryDirection {
                    case .right:
                        return (horizontal: 1.0, vertical: 1.0) // CORRECT
                    case .left:
                        return (horizontal: 1.0, vertical: 1.0) // CORRECT
                    case .up:
                        return (horizontal: 1.0, vertical: -1.0)
                    case .down:
                        return (horizontal: 1.0, vertical: 1.0) // CORRECT
                    default:
                        return (horizontal: 1.0, vertical: 1.0)
                    }
                case .upRight:
                    switch entryDirection {
                    case .right:
                        return (horizontal: -1.0, vertical: 1.0) // CORRECT
                    case .left:
                        return (horizontal: -1.0, vertical: 1.0) // CORRECT
                    case .up:
                        return (horizontal: -1.0, vertical: -1.0) // Flip vertically
                    case .down:
                        return (horizontal: -1.0, vertical: -1.0)
                    default:
                        return (horizontal: 1.0, vertical: 1.0)
                    }
                default:
                    return (horizontal: 1.0, vertical: 1.0)
                }
            }
            else {
                switch cell.orientation {
                case .downRight:
                    switch entryDirection {
                    case .right:
                        return (horizontal: 1.0, vertical: 1.0) // CORRECT
                    case .left:
                        return (horizontal: 1.0, vertical: 1.0) // CORRECT
                    case .up:
                        return (horizontal: 1.0, vertical: -1.0)
                    case .down:
                        return (horizontal: 1.0, vertical: -1.0) // CORRECT
                    default:
                        return (horizontal: 1.0, vertical: 1.0)
                    }
                case .upRight:
                    switch entryDirection {
                    case .right:
                        return (horizontal: 1.0, vertical: -1.0) // CORRECT
                    case .left:
                        return (horizontal: -1.0, vertical: 1.0) // CORRECT
                    case .up:
                        return (horizontal: -1.0, vertical: -1.0) // Flip vertically
                    case .down:
                        return (horizontal: -1.0, vertical: -1.0)
                    default:
                        return (horizontal: 1.0, vertical: 1.0)
                    }
                default:
                    return (horizontal: 1.0, vertical: 1.0)
                }
            }
            
        case 6:     // teleporter
            switch entryDirection {
            case .right:
                return (horizontal: 1.0, vertical: 1.0) // No mirroring
            case .left:
                return (horizontal: -1.0, vertical: 1.0) // Flip horizontally
            case .up:
                return (horizontal: 1.0, vertical: -1.0) // Flip vertically
            case .down:
                return (horizontal: 1.0, vertical: 1.0) // No mirroring
            default:
                return (horizontal: 1.0, vertical: 1.0)
            }
            
        case 9:     // rotator button
            switch entryDirection {
            case .right:
                return (horizontal: 1.0, vertical: 1.0) // No mirroring
            case .left:
                return (horizontal: -1.0, vertical: 1.0) // Flip horizontally
            case .up:
                return (horizontal: 1.0, vertical: -1.0) // Flip vertically
            case .down:
                return (horizontal: 1.0, vertical: 1.0) // No mirroring
            default:
                return (horizontal: 1.0, vertical: 1.0)
            }
            
        case 11:    // wall
            switch entryDirection {
            case .right:
                return (horizontal: 1.0, vertical: 1.0) // No mirroring
            case .left:
                return (horizontal: 1.0, vertical: 1.0) 
            case .up:
                return (horizontal: 1.0, vertical: 1.0)
            case .down:
                return (horizontal: 1.0, vertical: 1.0) // No mirroring
            default:
                return (horizontal: 1.0, vertical: 1.0)
            }
            
        case 5:     // tunnel
            switch cell.orientation {
            case .horizontal:
                switch entryDirection {
                case .right:
                    return (horizontal: 1.0, vertical: 1.0) // No mirroring
                case .left:
                    return (horizontal: 1.0, vertical: 1.0) // Flip horizontally
                case .up:
                    return (horizontal: 1.0, vertical: -1.0) // Flip vertically
                case .down:
                    return (horizontal: 1.0, vertical: 1.0) // No mirroring
                default:
                    return (horizontal: 1.0, vertical: 1.0)
                }
            case .vertical:
                switch entryDirection {
                case .right:
                    return (horizontal: 1.0, vertical: 1.0) // No mirroring
                case .left:
                    return (horizontal: -1.0, vertical: 1.0) // Flip horizontally
                case .up:
                    return (horizontal: 1.0, vertical: -1.0) // Flip vertically
                case .down:
                    return (horizontal: 1.0, vertical: 1.0) // No mirroring
                default:
                    return (horizontal: 1.0, vertical: 1.0)
                }
            default:
                return (horizontal: 1.0, vertical: 1.0)
            }
            
        case 8:     // directional bumper
            switch cell.orientation {
            case .topLeft:
                switch entryDirection {
                case .right:
                    return (horizontal: 1.0, vertical: -1.0) // No mirroring
                case .left:
                    return (horizontal: -1.0, vertical: 1.0) // Flip horizontally
                case .up:
                    return (horizontal: -1.0, vertical: -1.0) // Flip vertically
                case .down:
                    return (horizontal: 1.0, vertical: 1.0) // No mirroring
                default:
                    return (horizontal: 1.0, vertical: 1.0)
                }
            case .topRight:
                switch entryDirection {
                case .right:
                    return (horizontal: 1.0, vertical: 1.0) // No mirroring
                case .left:
                    return (horizontal: 1.0, vertical: 1.0) // Flip horizontally
                case .up:
                    return (horizontal: 1.0, vertical: -1.0) // Flip vertically
                case .down:
                    return (horizontal: 1.0, vertical: -1.0)
                default:
                    return (horizontal: 1.0, vertical: 1.0)
                }
            case .bottomLeft:
                switch entryDirection {
                case .right:
                    return (horizontal: 1.0, vertical: 1.0) // No mirroring
                case .left:
                    return (horizontal: 1.0, vertical: 1.0) // Flip horizontally
                case .up:
                    return (horizontal: 1.0, vertical: -1.0) // Flip vertically
                case .down:
                    return (horizontal: -1.0, vertical: 1.0) // No mirroring
                default:
                    return (horizontal: 1.0, vertical: 1.0)
                }
            case .bottomRight:
                switch entryDirection {
                case .right:
                    return (horizontal: 1.0, vertical: -1.0) // No mirroring
                case .left:
                    return (horizontal: -1.0, vertical: 1.0) // Flip horizontally
                case .up:
                    return (horizontal: -1.0, vertical: -1.0) // Flip vertically
                case .down:
                    return (horizontal: 1.0, vertical: 1.0) // No mirroring
                default:
                    return (horizontal: 1.0, vertical: 1.0)
                }
            default:
                return (horizontal: 1.0, vertical: 1.0)
            }
            
        case 12:     // triangle bumper
            switch cell.orientation {
            case .topLeft:
                switch entryDirection {
                case .right:
                    return (horizontal: 1.0, vertical: 1.0) // No mirroring
                case .left:
                    return (horizontal: -1.0, vertical: 1.0) // Flip horizontally
                case .up:
                    return (horizontal: 1.0, vertical: -1.0) // Flip vertically
                case .down:
                    return (horizontal: 1.0, vertical: 1.0) // No mirroring
                default:
                    return (horizontal: 1.0, vertical: 1.0)
                }
            case .topRight:
                switch entryDirection {
                case .right:
                    return (horizontal: 1.0, vertical: 1.0) // No mirroring
                case .left:
                    return (horizontal: -1.0, vertical: 1.0) // Flip horizontally
                case .up:
                    return (horizontal: 1.0, vertical: -1.0) // Flip vertically
                case .down:
                    return (horizontal: 1.0, vertical: 1.0) // No mirroring
                default:
                    return (horizontal: 1.0, vertical: 1.0)
                }
            case .bottomLeft:
                switch entryDirection {
                case .right:
                    return (horizontal: 1.0, vertical: 1.0) // No mirroring
                case .left:
                    return (horizontal: -1.0, vertical: 1.0) // Flip horizontally
                case .up:
                    return (horizontal: 1.0, vertical: -1.0) // Flip vertically
                case .down:
                    return (horizontal: 1.0, vertical: 1.0) // No mirroring
                default:
                    return (horizontal: 1.0, vertical: 1.0)
                }
            case .bottomRight:
                switch entryDirection {
                case .right:
                    return (horizontal: 1.0, vertical: 1.0) // No mirroring
                case .left:
                    return (horizontal: -1.0, vertical: 1.0) // Flip horizontally
                case .up:
                    return (horizontal: 1.0, vertical: -1.0) // Flip vertically
                case .down:
                    return (horizontal: 1.0, vertical: 1.0) // No mirroring
                default:
                    return (horizontal: 1.0, vertical: 1.0)
                }
            default:
                return (horizontal: 1.0, vertical: 1.0)
            }
            
        default:
            return (horizontal: 1.0, vertical: 1.0)
        }
    }
    
    // MARK: - Idle Animation Transformations
    
    private func getIdleAnimationRotation() -> Angle {
        // For idle animations, we use the cell's orientation to determine rotation
        // This is simpler than laser animations since we don't need entry direction
        guard let orientation = cell.orientation else { return .degrees(0) }
        
        let rotation: Angle
        switch orientation {
        case .horizontal: rotation = .degrees(0)
        case .vertical: rotation = .degrees(90)
        case .upRight: rotation = .degrees(90)
        case .upLeft: rotation = .degrees(0)
        case .downRight: rotation = .degrees(180)
        case .downLeft: rotation = .degrees(270)
        case .topLeft: rotation = .degrees(270)
        case .topRight: rotation = .degrees(0)
        case .bottomLeft: rotation = .degrees(180)
        case .bottomRight: rotation = .degrees(90)
        case .splitterUp: rotation = .degrees(0)
        case .splitterRight: rotation = .degrees(90)
        case .splitterDown: rotation = .degrees(180)
        case .splitterLeft: rotation = .degrees(270)
        default: rotation = .degrees(0)
        }
        
        // Debug logging for rotation calculation
        if cell.type != 0 {
            print("DEBUG: Idle[\(cell.type)]@(\(position.row),\(position.col)): \(orientation.name) → \(rotation.degrees)°")
        }
        
        return rotation
    }
    
    private func getIdleAnimationMirroring() -> (horizontal: CGFloat, vertical: CGFloat) {
        // For idle animations, we use the cell's orientation to determine mirroring
        // This is simpler than laser animations since we don't need entry direction
        guard let orientation = cell.orientation else { return (horizontal: 1.0, vertical: 1.0) }
        
        switch orientation {
        case .horizontal: return (horizontal: 1.0, vertical: 1.0)
        case .vertical: return (horizontal: 1.0, vertical: 1.0)
        case .upRight: return (horizontal: -1.0, vertical: 1.0) // Flip horizontally
        case .upLeft: return (horizontal: 1.0, vertical: 1.0)
        case .downRight: return (horizontal: 1.0, vertical: -1.0) // Flip vertically
        case .downLeft: return (horizontal: -1.0, vertical: -1.0) // Flip both
        case .topLeft: return (horizontal: 1.0, vertical: -1.0) // Flip vertically
        case .topRight: return (horizontal: -1.0, vertical: 1.0) // Flip horizontally
        case .bottomLeft: return (horizontal: -1.0, vertical: -1.0) // Flip both
        case .bottomRight: return (horizontal: 1.0, vertical: -1.0) // Flip vertically
        case .splitterUp: return (horizontal: 1.0, vertical: 1.0)
        case .splitterRight: return (horizontal: 1.0, vertical: 1.0)
        case .splitterDown: return (horizontal: 1.0, vertical: 1.0)
        case .splitterLeft: return (horizontal: 1.0, vertical: 1.0)
        default: return (horizontal: 1.0, vertical: 1.0)
        }
    }
    
    // MARK: - Helper Methods
    
    private func getCellBackgroundColor() -> Color {
        if isHighlighted {
            return Color.orange.opacity(0.3)
        } else if isSelected {
            if viewModel.isAnswerConfirmed {
                switch viewModel.selectedCellState {
                case .correct:
                    return Color.green
                case .incorrect:
                    return Color.red
                case .none:
                    return Color.gray
                }
            } else {
                return Color.blue
            }
        } else if isEdge {
            return Color.gray.opacity(0.6)
        } else {
            return Color.gray
        }
    }
    
    private func getImageName() -> String {
        let imageName: String
        switch currentCell.type {
        case UnifiedGridManager.EMPTY, UnifiedGridManager.INBALLPATH:
            imageName = isEdge ? "Grid_Cell_Edge" : "Grid_Cell_Center"
        case UnifiedGridManager.ENTRY:
            imageName = "Grid_Cell_Start"
        case UnifiedGridManager.EXIT:
            imageName = "Grid_Cell_Edge"
        case UnifiedGridManager.BUMPER:
            imageName = "Bumper"
        case UnifiedGridManager.TUNNEL:
            imageName = "Tunnel"
        case UnifiedGridManager.TELEPORTER:
            if let index = currentCell.teleporterIndex {
                imageName = "Teleporter_\(["One", "Two", "Three", "Four", "Five"][index])"
            } else {
                imageName = "Teleporter_One"
            }
        case UnifiedGridManager.ACTIVATEDBUMPER:
            imageName = currentCell.hasBeenActivated ? "Activated_Bumper_2" : "Activated_Bumper_1"
        case UnifiedGridManager.DIRECTIONALBUMPER:
            imageName = "Directional_Bumper"
        case UnifiedGridManager.SPLITTER:
            imageName = "Splitter"
        case UnifiedGridManager.ROTATORBUTTON:
            imageName = "Rotator"
        case UnifiedGridManager.WALL:
            imageName = "Wall"
        default:
            imageName = isEdge ? "Grid_Cell_Edge" : "Grid_Cell_Center"
        }
        
        return imageName
    }
    
    private func getRotationAngle() -> Angle {
        guard let orientation = currentCell.orientation else { return .degrees(0) }
        var angle: Angle = .degrees(0)
        switch orientation {
        case .horizontal: angle = .degrees(0)
        case .vertical: angle = .degrees(90)
        case .upRight: angle = .degrees(90)
        case .upLeft: angle = .degrees(0)
        case .downRight: angle = .degrees(180)
        case .downLeft: angle = .degrees(270)
        case .topLeft: angle = .degrees(270)
        case .topRight: angle = .degrees(0)
        case .bottomLeft: angle = .degrees(180)
        case .bottomRight: angle = .degrees(90)
        case .splitterUp: angle = .degrees(0)
        case .splitterRight: angle = .degrees(90)
        case .splitterDown: angle = .degrees(180)
        case .splitterLeft: angle = .degrees(270)
        default: angle = .degrees(0)
        }
        return angle
    }
    
    private func getStartCellRotation() -> Angle {
        let gridSize = gridManager.grid.count
        // Top edge
        if position.row == 0 {
            return .degrees(180)
        }
        // Bottom edge
        else if position.row == gridSize - 1 {
            return .degrees(0)
        }
        // Left edge
        else if position.col == 0 {
            return .degrees(90)
        }
        // Right edge
        else if position.col == gridSize - 1 {
            return .degrees(270)
        }
        return .degrees(0)
    }
    
    private func getEdgeCellRotation(entryDirection: Direction) -> Angle {
        // For edge cells (type 2), the rotation is based on the entry direction
        switch entryDirection {
        case .right:
            return .degrees(0) // No rotation needed
        case .left:
            return .degrees(180)
        case .up:
            return .degrees(270)
        case .down:
            return .degrees(90)
        default:
            return .degrees(0)
        }
    }
    
    private func getLaserAnimationScale() -> CGFloat {
        // Get the laser direction from the viewModel or gridManager
        // For now, return 1.0 as placeholder
        // TODO: Implement based on actual laser direction logic
        return 1.0
    }
}
