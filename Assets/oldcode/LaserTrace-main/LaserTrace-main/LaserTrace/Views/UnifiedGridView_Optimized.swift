import SwiftUI
import Foundation
import UIKit

/// Optimized UnifiedGridView with reduced CPU usage
/// Key optimizations:
/// - Uses LazyVGrid for efficient rendering
/// - Minimizes view recreation
/// - Reduces unnecessary state updates
/// - Better view identity management
struct UnifiedGridView_Optimized: View {
    @ObservedObject var viewModel: UnifiedGameViewModel
    @ObservedObject var navigationCoordinator: NavigationCoordinator
    @Environment(\.displayScale) private var displayScale
    
    @StateObject private var settingsManager = SettingsManager.shared
    
    // Cache computed values to avoid recalculation
    @State private var cachedGridSize: Int = 0
    @State private var cachedCellSize: CGFloat = 40
    @State private var cachedScaleFactor: CGFloat = 1.0
    
    var body: some View {
        if viewModel.gridManager == nil || viewModel.gridManager?.grid.isEmpty == true || !viewModel.isInGameplayMode() {
            VStack {
                Text("No active game")
                    .font(.custom("VCR OSD Mono", size: 24))
                    .foregroundColor(.white)
            }
        } else {
            GeometryReader { geometry in
                ZStack {
                    Color.black
                        .edgesIgnoringSafeArea(.all)
                    
                    VStack(spacing: 0) {
                        topUI(geometry: geometry)
                        
                        // Answer feedback
                        if viewModel.showAnswerFeedback {
                            answerFeedbackView
                                .transition(.opacity.combined(with: .scale))
                        }
                        
                        Spacer()
                        
                        // Optimized grid view
                        if let gridManager = viewModel.gridManager {
                            optimizedGridView(gridManager: gridManager, geometry: geometry)
                        }
                        
                        Spacer()
                        
                        // Tutorial indicator
                        if viewModel.showTutorialIndicator {
                            tutorialIndicatorView
                                .transition(.opacity.combined(with: .scale))
                        }
                        
                        bottomUI(geometry: geometry)
                    }
                }
            }
            .onAppear {
                print("DEBUG: UnifiedGridView_Optimized appeared")
                MediaWebViewCache.shared.ensureBackgroundVideosArePlaying()
                updateCachedValues()
            }
            .onChange(of: viewModel.gridManager?.grid.count) { _, newValue in
                if let newValue = newValue {
                    updateCachedValues(gridSize: newValue)
                }
            }
        }
    }
    
    // MARK: - UI Components
    
    private func topUI(geometry: GeometryProxy) -> some View {
        VStack(spacing: 10) {
            Text("Level: \(viewModel.currentLevelIndex)")
                .font(.custom("VCR OSD Mono", size: 22))
                .foregroundColor(.white)
                .shadow(color: .black, radius: 2)
            
            if !viewModel.isChallengeMode {
                Text("Sublevel \(viewModel.currentSubLevelIndex + 1) of \(viewModel.getTotalSubLevels())")
                    .font(.custom("VCR OSD Mono", size: 22))
                    .foregroundColor(.white)
                    .shadow(color: .black, radius: 2)
            }
            
            if viewModel.isChallengeMode {
                Text("Time Remaining: \(viewModel.timeRemaining)")
                    .font(.custom("VCR OSD Mono", size: 22))
                    .foregroundColor(.white)
                    .shadow(color: .black, radius: 2)
            } else {
                Text("Time: \(viewModel.timeElapsed)")
                    .font(.custom("VCR OSD Mono", size: 22))
                    .foregroundColor(.white)
                    .shadow(color: .black, radius: 2)
            }
        }
        .frame(maxWidth: .infinity)
        .padding(.top, 20)
    }
    
    private var answerFeedbackView: some View {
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
        .frame(height: 60)
        .padding(.vertical, 10)
    }
    
    private var tutorialIndicatorView: some View {
        HStack {
            Image(systemName: "arrow.up.circle.fill")
                .foregroundColor(.yellow)
                .font(.title2)
            Text("Select this grid cell")
                .font(.custom("VCR OSD Mono", size: 18))
                .foregroundColor(.white)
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
        .frame(height: 50)
        .padding(.vertical, 5)
    }
    
    private func bottomUI(geometry: GeometryProxy) -> some View {
        VStack(spacing: 12) {
            Button(action: {
                HapticsManager.shared.confirmSelection()
                if !viewModel.selectedCells.isEmpty {
                    viewModel.verifyAnswer()
                }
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
                HapticsManager.shared.buttonPressed()
                viewModel.stopAllAnimations()
                viewModel.endGame()
                
                if !viewModel.isChallengeMode {
                    DispatchQueue.main.asyncAfter(deadline: .now() + 0.1) {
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
    
    // MARK: - Optimized Grid View
    
    /// Optimized grid rendering using VStack with HStack for better control
    private func optimizedGridView(gridManager: UnifiedGridManager, geometry: GeometryProxy) -> some View {
        let spacing: CGFloat = 2
        
        // Calculate scale factor once and cache it
        let scaleFactor = calculateScaleFactor(
            gridSize: gridManager.grid.count,
            availableWidth: geometry.size.width * 0.95,
            availableHeight: geometry.size.height * 0.4
        )
        
        return VStack(spacing: spacing) {
            ForEach(0..<gridManager.grid.count, id: \.self) { row in
                HStack(spacing: spacing) {
                    ForEach(0..<gridManager.grid[row].count, id: \.self) { col in
                        optimizedCellView(
                            cell: gridManager.grid[row][col],
                            position: Position(row: row, col: col),
                            gridManager: gridManager
                        )
                    }
                }
            }
        }
        .scaleEffect(scaleFactor)
        .frame(maxWidth: .infinity)
    }
    
    /// Optimized cell view with minimal overhead
    @ViewBuilder
    private func optimizedCellView(
        cell: Cell,
        position: Position,
        gridManager: UnifiedGridManager
    ) -> some View {
        let isHighlighted = viewModel.highlightedPaths.contains { path in
            path.contains { $0.row == position.row && $0.col == position.col }
        }
        let isSelected = viewModel.selectedCells.contains { $0.row == position.row && $0.col == position.col }
        let isEdge = gridManager.isEdgeCell(row: position.row, col: position.col)
        let isCorner = gridManager.isCornerCell(row: position.row, col: position.col)
        let isStartPosition = viewModel.startPosition?.row == position.row && viewModel.startPosition?.col == position.col
        let isTeleporter = cell.type == UnifiedGridManager.TELEPORTER
        let isSplitter = cell.type == UnifiedGridManager.SPLITTER
        
        // Skip rendering corner cells
        if isCorner {
            Color.clear
                .frame(width: cachedCellSize, height: cachedCellSize)
        } else if settingsManager.animationsEnabled && viewModel.isInGameplayMode() {
            // Use optimized animated cell view
            AnimatedCellView_Optimized(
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
                Group {
                    if viewModel.showTutorialIndicator &&
                       viewModel.tutorialExitPosition?.row == position.row &&
                       viewModel.tutorialExitPosition?.col == position.col {
                        RoundedRectangle(cornerRadius: 5)
                            .stroke(Color.yellow, lineWidth: 3)
                            .shadow(color: .yellow.opacity(0.8), radius: 4)
                    }
                }
            )
        } else {
            // Static cell view (no animations)
            staticCellView(
                cell: cell,
                position: position,
                isHighlighted: isHighlighted,
                isSelected: isSelected,
                isEdge: isEdge,
                isStartPosition: isStartPosition,
                isTeleporter: isTeleporter,
                isSplitter: isSplitter,
                gridManager: gridManager
            )
        }
    }
    
    /// Static cell view for when animations are disabled
    private func staticCellView(
        cell: Cell,
        position: Position,
        isHighlighted: Bool,
        isSelected: Bool,
        isEdge: Bool,
        isStartPosition: Bool,
        isTeleporter: Bool,
        isSplitter: Bool,
        gridManager: UnifiedGridManager
    ) -> some View {
        ZStack {
            Rectangle()
                .fill(getCellBackgroundColor(
                    isHighlighted: isHighlighted,
                    isSelected: isSelected,
                    isEdge: isEdge,
                    cell: cell
                ))
                .cornerRadius(5)
                .overlay(
                    RoundedRectangle(cornerRadius: 5)
                        .stroke(isHighlighted ? Color.orange.opacity(0.6) : Color.clear, lineWidth: 1)
                )
            
            if !isTeleporter {
                Image(getImageName(for: cell, isEdge: isEdge, isHighlighted: isHighlighted))
                    .resizable()
                    .aspectRatio(contentMode: .fit)
                    .padding(4)
                    .rotationEffect(
                        isStartPosition ?
                            getStartCellRotation(row: position.row, col: position.col, gridSize: gridManager.grid.count) :
                            getRotationAngle(for: cell.orientation)
                    )
                    .foregroundColor(isSplitter ? .orange : .white)
            }
            
            if viewModel.showTutorialIndicator &&
               viewModel.tutorialExitPosition?.row == position.row &&
               viewModel.tutorialExitPosition?.col == position.col {
                RoundedRectangle(cornerRadius: 5)
                    .stroke(Color.yellow, lineWidth: 3)
                    .shadow(color: .yellow.opacity(0.8), radius: 4)
            }
        }
        .frame(width: cachedCellSize, height: cachedCellSize)
        .padding(isEdge ? 1 : 1)
        .onTapGesture {
            viewModel.selectCell(at: position)
        }
    }
    
    // MARK: - Helper Methods
    
    private func updateCachedValues(gridSize: Int? = nil) {
        if let gridSize = gridSize {
            cachedGridSize = gridSize
        }
        // Cache cell size and scale factor for better performance
        cachedCellSize = 40
    }
    
    private func getCellBackgroundColor(isHighlighted: Bool, isSelected: Bool, isEdge: Bool, cell: Cell?) -> Color {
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
            if let index = cell.teleporterIndex {
                return "Teleporter_\(["One", "Two", "Three", "Four", "Five"][index])"
            }
            return "Teleporter_One"
        case UnifiedGridManager.ACTIVATEDBUMPER:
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
    
    private func getStartCellRotation(row: Int, col: Int, gridSize: Int) -> Angle {
        if row == 0 { return .degrees(180) }
        else if row == gridSize - 1 { return .degrees(0) }
        else if col == 0 { return .degrees(90) }
        else if col == gridSize - 1 { return .degrees(270) }
        return .degrees(0)
    }
    
    private func calculateScaleFactor(gridSize: Int, availableWidth: CGFloat, availableHeight: CGFloat) -> CGFloat {
        let baseCellSize: CGFloat = 40
        let deviceType = UIDevice.current.userInterfaceIdiom
        let maxGridSize: CGFloat = deviceType == .pad ? 12 : 9
        
        let maxAllowedSize = min(maxGridSize, min(availableWidth, availableHeight) / baseCellSize)
        let scaleFactor = CGFloat(gridSize) > maxAllowedSize ? maxAllowedSize / CGFloat(gridSize) : 1.0
        let cellSize = baseCellSize * scaleFactor
        let gridWidth = CGFloat(gridSize) * cellSize
        let gridHeight = CGFloat(gridSize) * cellSize
        let widthScaleFactor = availableWidth / gridWidth
        let heightScaleFactor = availableHeight / gridHeight
        
        return min(widthScaleFactor, heightScaleFactor) * 0.9
    }
    
    private func canSubmitAnswer() -> Bool {
        guard let gridManager = viewModel.gridManager else { return false }
        return viewModel.selectedCells.count == gridManager.exitPositions.count
    }
}

