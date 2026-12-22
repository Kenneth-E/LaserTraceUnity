import SwiftUI
import Foundation
import UIKit

struct UnifiedGridView: View {
    @ObservedObject var viewModel: UnifiedGameViewModel
    @ObservedObject var navigationCoordinator: NavigationCoordinator
    @Environment(\.displayScale) private var displayScale
    
    // Use settings manager for animation control - use @StateObject to prevent retain cycles
    @StateObject private var settingsManager = SettingsManager.shared
    
    var body: some View {
        // Only render the grid if we're actually in a game state and in gameplay mode
        if viewModel.gridManager == nil || viewModel.gridManager?.grid.isEmpty == true || !viewModel.isInGameplayMode() {
            // Show a placeholder when not in game state
            VStack {
                Text("No active game")
                    .font(.custom("VCR OSD Mono", size: 24))
                    .foregroundColor(.white)
            }
        } else {
            GeometryReader { geometry in
                ZStack {
                    // Background removed - using solid color instead
                    Color.black
                        .edgesIgnoringSafeArea(.all)
                    
                    VStack {
                        topUI(geometry: geometry)
                        
                        // Answer feedback notification (above grid) - Increased reserved space
                        VStack {
                            if viewModel.showAnswerFeedback {
                                HStack {
                                    Image(systemName: viewModel.answerFeedbackColor == .green ? "checkmark.circle.fill" : "xmark.circle.fill")
                                        .foregroundColor(viewModel.answerFeedbackColor)
                                        .font(.title2)
                                    Text(viewModel.answerFeedback)
                                        .font(.custom("VCR OSD Mono", size: 18))
                                        .foregroundColor(.white)
                                        .multilineTextAlignment(.center)
                                }
                                .padding(.vertical, 8)
                                .padding(.horizontal, 16)
                                .background(
                                    RoundedRectangle(cornerRadius: 8)
                                        .fill(Color.black.opacity(0.8))
                                        .shadow(color: .black.opacity(0.5), radius: 3)
                                        .overlay(
                                            RoundedRectangle(cornerRadius: 8)
                                                .stroke(viewModel.answerFeedbackColor, lineWidth: 2)
                                        )
                                )
                                .transition(.opacity.combined(with: .scale))
                            }
                        }
                        .frame(height: 60) // Increased reserved space for answer feedback
                        .padding(.vertical, 10) // Add padding to prevent overlap
                        
                        Spacer()
                        
                        if let gridManager = viewModel.gridManager {
                            gridView(gridManager: gridManager, geometry: geometry)
                        }
                        
                        Spacer()
                        
                        // Tutorial indicator (below grid, above buttons) - Fixed positioning
                        VStack {
                            if viewModel.showTutorialIndicator {
                                HStack {
                                    Image(systemName: "arrow.up.circle.fill")
                                        .foregroundColor(.yellow)
                                        .font(.title2)
                                    Text("Select this grid cell")
                                        .font(.custom("VCR OSD Mono", size: 18))
                                        .foregroundColor(.white)
                                        .multilineTextAlignment(.center)
                                }
                                .padding(.vertical, 8)
                                .padding(.horizontal, 16)
                                .background(
                                    RoundedRectangle(cornerRadius: 8)
                                        .fill(Color.black.opacity(0.8))
                                        .shadow(color: .black.opacity(0.5), radius: 3)
                                        .overlay(
                                            RoundedRectangle(cornerRadius: 8)
                                                .stroke(Color.yellow, lineWidth: 2)
                                        )
                                )
                                .transition(.opacity.combined(with: .scale))
                            }
                        }
                        .frame(height: 50) // Reserve space for tutorial indicator
                        .padding(.vertical, 5) // Add padding to prevent layout shifts
                        
                        bottomUI(geometry: geometry)
                    }
                    // Processing popup removed to reduce UI clutter during laser animations
                }
            }
            .onAppear {
                        print("DEBUG: UnifiedGridView appeared - GridManager: \(viewModel.gridManager == nil ? "nil" : "ready")")
                        // Ensure background videos are playing
                        MediaWebViewCache.shared.ensureBackgroundVideosArePlaying()
            }
        }
    }
    
    private func topUI(geometry: GeometryProxy) -> some View {
        VStack(spacing: 10) {
            Text("Level: \(viewModel.currentLevelIndex)")
                .font(.custom("VCR OSD Mono", size: 22))
                .foregroundColor(.white)
                .shadow(color: .black, radius: 2, x: 0, y: 0)
            
            if !viewModel.isChallengeMode {
                Text("Sublevel \(viewModel.currentSubLevelIndex + 1) of \(viewModel.getTotalSubLevels())")
                    .font(.custom("VCR OSD Mono", size: 22))
                    .foregroundColor(.white)
                    .shadow(color: .black, radius: 2, x: 0, y: 0)
            }
            
            if viewModel.isChallengeMode {
                Text("Time Remaining: \(viewModel.timeRemaining)")
                    .font(.custom("VCR OSD Mono", size: 22))
                    .foregroundColor(.white)
                    .shadow(color: .black, radius: 2, x: 0, y: 0)
            } else {
                Text("Time: \(viewModel.timeElapsed)")
                    .font(.custom("VCR OSD Mono", size: 22))
                    .foregroundColor(.white)
                    .shadow(color: .black, radius: 2, x: 0, y: 0)
            }
        }
        .frame(maxWidth: .infinity)
        .padding(.top, 20)
    }
    
    private var gameUI: some View {
        VStack(spacing: 10) {
            Text("Level: \(viewModel.currentLevelIndex)")
                .font(.custom("VCR OSD Mono", size: 22))
                .foregroundColor(.white)
                .shadow(color: .black, radius: 2, x: 0, y: 0)
            
            if !viewModel.isChallengeMode {
                Text("Sublevel \(viewModel.currentSubLevelIndex + 1) of \(viewModel.getTotalSubLevels())")
                    .font(.custom("VCR OSD Mono", size: 22))
                    .foregroundColor(.white)
                    .shadow(color: .black, radius: 2, x: 0, y: 0)
            }
            
            if viewModel.isChallengeMode {
                Text("Time Remaining: \(viewModel.timeRemaining)")
                    .font(.custom("VCR OSD Mono", size: 22))
                    .foregroundColor(.white)
                    .shadow(color: .black, radius: 2, x: 0, y: 0)
            } else {
                Text("Time: \(viewModel.timeElapsed)")
                    .font(.custom("VCR OSD Mono", size: 22))
                    .foregroundColor(.white)
                    .shadow(color: .black, radius: 2, x: 0, y: 0)
            }
        }
        .frame(maxWidth: .infinity)
        .padding(.top, 20)
    }
    
    private func bottomUI(geometry: GeometryProxy) -> some View {
        VStack(spacing: 12) {
            Button(action: {
                print("\n=== Confirm Selection Button ===")
                print("DEBUG: Button pressed - Cells: \(viewModel.selectedCells.count), Confirmed: \(viewModel.isAnswerConfirmed)")
                
                // Haptic feedback for button press
                HapticsManager.shared.confirmSelection()
                
                if !viewModel.selectedCells.isEmpty {
                    viewModel.verifyAnswer()
                }
                print("=== End Confirm Selection Button ===\n")
            }) {
                Text("Confirm Selection")
                    .font(.custom("VCR OSD Mono", size: 18))
                    .foregroundColor(.white)
                    .padding(.vertical, 10)
                    .padding(.horizontal, 16)
                    .frame(width: min(geometry.size.width * 0.8, 280))
                    .background(
                        RoundedRectangle(cornerRadius: 10)
                            .fill(canSubmitAnswer() ? Color.blue : Color.gray)
                            .shadow(color: .black.opacity(0.3), radius: 3)
                            .overlay(
                                RoundedRectangle(cornerRadius: 10)
                                    .stroke(Color.white, lineWidth: 2)
                            )
                    )
            }
            .disabled(!canSubmitAnswer() || viewModel.isInTransition)
            
            Button(action: {
                // Haptic feedback for reset button
                HapticsManager.shared.cancelSelection()
                viewModel.cancelSelection()
            }) {
                Text("Reset Selection")
                    .font(.custom("VCR OSD Mono", size: 18))
                    .foregroundColor(.white)
                    .padding(.vertical, 10)
                    .padding(.horizontal, 16)
                    .frame(width: min(geometry.size.width * 0.8, 280))
                    .background(
                        RoundedRectangle(cornerRadius: 10)
                            .fill(!viewModel.selectedCells.isEmpty ? Color.orange : Color.gray)
                            .shadow(color: .black.opacity(0.3), radius: 3)
                            .overlay(
                                RoundedRectangle(cornerRadius: 10)
                                    .stroke(Color.white, lineWidth: 2)
                            )
                    )
            }
            .disabled(viewModel.selectedCells.isEmpty || viewModel.isInTransition)
            
            Button("End Game") {
                print("DEBUG: End Game pressed")
                
                // Haptic feedback for end game button
                HapticsManager.shared.buttonPressed()
                
                // First, stop all animations
                viewModel.stopAllAnimations()
                
                // Then end the game
                if viewModel.isChallengeMode {
                    viewModel.endGame()
                } else {
                    viewModel.endGame()
                    
                    // Add a small delay to ensure cleanup is complete before navigation
                    DispatchQueue.main.asyncAfter(deadline: .now() + 0.1) {
                        print("DEBUG: Navigating to level selection")
                        navigationCoordinator.navigate(to: .levelSelection)
                    }
                }
            }
            .font(.custom("VCR OSD Mono", size: 18))
            .foregroundColor(.white)
            .padding(.vertical, 10)
            .padding(.horizontal, 16)
            .frame(width: min(geometry.size.width * 0.8, 280))
            .background(
                RoundedRectangle(cornerRadius: 10)
                    .fill(viewModel.isInTransition ? Color.gray : Color.red)
                    .shadow(color: .black.opacity(0.3), radius: 3)
                    .overlay(
                        RoundedRectangle(cornerRadius: 10)
                            .stroke(Color.white, lineWidth: 2)
                    )
            )
            .disabled(viewModel.isInTransition)
        }
        .frame(maxWidth: .infinity)
        .padding(.bottom, 20)
    }
    
    private func gridView(gridManager: UnifiedGridManager, geometry: GeometryProxy) -> some View {
        let spacing: CGFloat = 2
        
        return VStack(spacing: spacing) {
            ForEach(0..<gridManager.grid.count, id: \.self) { row in
                HStack(spacing: spacing) {
                    ForEach(0..<gridManager.grid[row].count, id: \.self) { col in
                        let cell = gridManager.grid[row][col]
                        let position = Position(row: row, col: col)
                        let isHighlighted = viewModel.highlightedPaths.contains { path in
                            path.contains { $0.row == row && $0.col == col }
                        }
                        let isSelected = viewModel.selectedCells.contains { $0.row == row && $0.col == col }
                        let isEdge = gridManager.isEdgeCell(row: row, col: col)
                        let isCorner = gridManager.isCornerCell(row: row, col: col)
                        let isStartPosition = viewModel.startPosition?.row == row && viewModel.startPosition?.col == col
                        let isTeleporter = cell.type == UnifiedGridManager.TELEPORTER
                        let isSplitter = cell.type == UnifiedGridManager.SPLITTER
                        
                        if settingsManager.animationsEnabled && !isCorner && viewModel.isInGameplayMode() {
                            // Use animated cell view when animations are enabled and in gameplay mode
                            AnimatedCellView(
                                cell: cell,
                                position: position,
                                isHighlighted: isHighlighted,
                                isSelected: isSelected,
                                isEdge: isEdge,
                                isCorner: isCorner,
                                isStartPosition: isStartPosition,
                                isTeleporter: isTeleporter,
                                isSplitter: isSplitter,
                                gridManager: gridManager,
                                viewModel: viewModel
                            )
                            .overlay(
                                // Tutorial indicator for exit cells
                                Group {
                                    if viewModel.showTutorialIndicator && 
                                       viewModel.tutorialExitPosition?.row == row && 
                                       viewModel.tutorialExitPosition?.col == col {
                                        RoundedRectangle(cornerRadius: 5)
                                            .stroke(Color.yellow, lineWidth: 3)
                                            .shadow(color: .yellow.opacity(0.8), radius: 4)
                                    }
                                }
                            )
                        } else if !isCorner {
                            // Fallback to existing cell rendering
                            ZStack {
                                Rectangle()
                                    .fill(getCellBackgroundColor(isHighlighted: isHighlighted, isSelected: isSelected, isEdge: isEdge, cell: cell))
                                    .cornerRadius(5)
                                    .overlay(
                                        RoundedRectangle(cornerRadius: 5)
                                            .stroke(isHighlighted ? Color.orange.opacity(0.6) : Color.clear, lineWidth: 1)
                                    )
                            
                                if isTeleporter {
                                
                                } else {
                                    Image(getImageName(for: cell, isEdge: isEdge, isHighlighted: isHighlighted))
                                        .resizable()
                                        .aspectRatio(contentMode: .fit)
                                        .padding(4)
                                        .rotationEffect(isStartPosition ? 
                                            getStartCellRotation(row: row, col: col, gridSize: gridManager.grid.count) :
                                            getRotationAngle(for: cell.orientation))
                                        .foregroundColor(isSplitter ? .orange : .white)
                                }
                                
                                // Tutorial indicator for exit cells
                                if viewModel.showTutorialIndicator && 
                                   viewModel.tutorialExitPosition?.row == row && 
                                   viewModel.tutorialExitPosition?.col == col {
                                    RoundedRectangle(cornerRadius: 5)
                                        .stroke(Color.yellow, lineWidth: 3)
                                        .shadow(color: .yellow.opacity(0.8), radius: 4)
                                }
                            }
                            .frame(width: 40, height: 40)
                            .padding(isEdge ? 1 : 1)
                            .animation(.easeInOut(duration: 0.3), value: isHighlighted)
                            .onTapGesture {
                                viewModel.selectCell(at: Position(row: row, col: col))
                            }
                        }
                    }
                }
            }
        }
        .scaleEffect(calculateScaleFactor(gridSize: gridManager.grid.count, 
                                        availableWidth: geometry.size.width * 0.95,
                                        availableHeight: geometry.size.height * 0.4))
        .frame(maxWidth: .infinity)
    }
    
    private func getCellBackgroundColor(isHighlighted: Bool, isSelected: Bool, isEdge: Bool, cell: Cell?) -> Color {
        
        // Standard coloring for other cells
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
            // Remove grey outline for center cells - make them transparent
            return Color.clear
        }
    }
    
    private func getStrokeColor(isSelected: Bool) -> Color {
        if isSelected {
            if viewModel.isAnswerConfirmed {
                switch viewModel.selectedCellState {
                case .correct:
                    return .green
                case .incorrect:
                    return .red
                case .none:
                    return .gray
                }
            } else {
                return .blue
            }
        } else {
            return .gray
        }
    }
    
    // Get a unique color for each teleporter index
    private func getTeleporterColor(index: Int) -> Color {
        let colors: [Color] = [
            .red, .blue, .green, .orange, .purple
        ]
        
        // Use modulo to handle more teleporters than we have colors
        let colorIndex = index % colors.count
        return colors[colorIndex]
    }
    
    private func getImageName(for cell: Cell, isEdge: Bool, isHighlighted: Bool) -> String {
        switch cell.type {
        case UnifiedGridManager.EMPTY, UnifiedGridManager.INBALLPATH:
            return isEdge ? "Grid_Cell_Edge" : "Grid_Cell_Center"
        case UnifiedGridManager.ENTRY:
            return "Grid_Cell_Start"
        case UnifiedGridManager.BUMPER:
            return "Bumper"
        case UnifiedGridManager.TUNNEL:
            return "Tunnel"
        case UnifiedGridManager.TELEPORTER:
            // Return the appropriate teleporter image based on index
            if let index = cell.teleporterIndex {
                return "Teleporter_\(["One", "Two", "Three", "Four", "Five"][index])"
            }
            return "Teleporter_One" // Fallback to first teleporter if index is nil
        case UnifiedGridManager.ACTIVATEDBUMPER:
            // Always use the activated version if hasBeenActivated is true
            return cell.hasBeenActivated ? "Activated_Bumper_2" : "Activated_Bumper_1"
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
    
    private func getRotationAngle(for orientation: GridOrientation?) -> Angle {
        guard let orientation = orientation else { return .degrees(0) }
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
    
    private func getStartCellRotation(row: Int, col: Int, gridSize: Int) -> Angle {
        // Top edge
        if row == 0 {
            return .degrees(180)
        }
        // Bottom edge
        else if row == gridSize - 1 {
            return .degrees(0)
        }
        // Left edge
        else if col == 0 {
            return .degrees(90)
        }
        // Right edge
        else if col == gridSize - 1 {
            return .degrees(270)
        }
        return .degrees(0)
    }
    
    // Helper function to calculate the appropriate scale factor for the grid
    private func calculateScaleFactor(gridSize: Int, availableWidth: CGFloat, availableHeight: CGFloat) -> CGFloat {
        // Base cell size that works well on most devices
        let baseCellSize: CGFloat = 40
        
        // Device-specific adjustments
        let deviceType = UIDevice.current.userInterfaceIdiom
        let maxGridSize: CGFloat
        
        switch deviceType {
        case .pad:
            // iPad can handle larger grids
            // TODO: change later, no reason do discriminate against phones
            maxGridSize = 12
        case .phone:
            // iPhone needs more conservative sizing
            maxGridSize = 9
        default:
            maxGridSize = 9
        }
        
        // Calculate the maximum allowed grid size based on available space
        let maxAllowedSize = min(maxGridSize, min(availableWidth, availableHeight) / baseCellSize)
        
        // If the grid is larger than the maximum allowed size, scale it down
        let scaleFactor = CGFloat(gridSize) > maxAllowedSize ? maxAllowedSize / CGFloat(gridSize) : 1.0
        
        // Calculate the final cell size
        let cellSize = baseCellSize * scaleFactor
        
        // Calculate the grid dimensions
        let gridWidth = CGFloat(gridSize) * cellSize
        let gridHeight = CGFloat(gridSize) * cellSize
        
        // Calculate scale factors for both dimensions
        let widthScaleFactor = availableWidth / gridWidth
        let heightScaleFactor = availableHeight / gridHeight
        
        // Use the smaller scale factor to ensure grid fits both dimensions
        // Add a small padding factor (0.9) to ensure some margin
        return min(widthScaleFactor, heightScaleFactor) * 0.9
    }
    
    private func canSubmitAnswer() -> Bool {
        let gridManager = viewModel.gridManager
        guard let gridManager = gridManager else { return false }
        
        let selectedCellsCount = viewModel.selectedCells.count
        let exitPositionsCount = gridManager.exitPositions.count
        
        return selectedCellsCount == exitPositionsCount
    }
} 
 
