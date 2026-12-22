import SwiftUI

struct AnimationTestView: View {
    @ObservedObject private var settingsManager = SettingsManager.shared
    @ObservedObject private var animationManager = AnimationManager.shared
    @ObservedObject private var validator = AnimationFileValidator.shared
    @State private var testPosition = Position(row: 0, col: 0)
    @State private var showValidationView = false
    
    // Test cells for different types
    private let testCells: [Cell] = [
        Cell(type: UnifiedGridManager.BUMPER, orientation: .horizontal, originalOrientation: .horizontal, teleporterIndex: nil),
        Cell(type: UnifiedGridManager.TUNNEL, orientation: .vertical, originalOrientation: .vertical, teleporterIndex: nil),
        Cell(type: UnifiedGridManager.ROTATORBUTTON, orientation: .horizontal, originalOrientation: .horizontal, teleporterIndex: nil),
        Cell(type: UnifiedGridManager.SPLITTER, orientation: .splitterUp, originalOrientation: .splitterUp, teleporterIndex: nil),
        Cell(type: UnifiedGridManager.TELEPORTER, orientation: .horizontal, originalOrientation: .horizontal, teleporterIndex: 0),
        Cell(type: UnifiedGridManager.ACTIVATEDBUMPER, orientation: .horizontal, originalOrientation: .horizontal, teleporterIndex: nil, hasBeenActivated: false)
    ]
    
    var body: some View {
        NavigationView {
            VStack(spacing: 20) {
                Text("Animation Test")
                    .font(.title)
                    .padding()
                
                // Settings
                VStack {
                    Toggle("Enable Animations", isOn: $settingsManager.animationsEnabled)
                        .padding()
                    
                    Toggle("Laser Animations Only", isOn: $settingsManager.laserOnlyMode)
                        .padding()
                        .foregroundColor(.blue)
                    
                    Text("Current Setting: \(settingsManager.animationsEnabled ? "Enabled" : "Disabled")")
                        .foregroundColor(.secondary)
                    
                    if settingsManager.animationsEnabled {
                        Text("Mode: \(settingsManager.laserOnlyMode ? "Laser Only" : "Full Animations")")
                            .foregroundColor(.blue)
                    }
                }
                .padding()
                .background(Color.gray.opacity(0.1))
                .cornerRadius(10)
                
                // Validation Status
                validationStatusSection
                
                // Test cells
                LazyVGrid(columns: Array(repeating: GridItem(.flexible()), count: 3), spacing: 10) {
                    ForEach(Array(testCells.enumerated()), id: \.offset) { index, cell in
                        let position = Position(row: index, col: 0)
                        
                        if settingsManager.animationsEnabled {
                            AnimatedCellView(
                                cell: cell,
                                position: position,
                                isHighlighted: false,
                                isSelected: false,
                                isEdge: false,
                                isCorner: false,
                                isStartPosition: false,
                                isTeleporter: cell.type == UnifiedGridManager.TELEPORTER,
                                isSplitter: cell.type == UnifiedGridManager.SPLITTER,
                                gridManager: createTestGridManager(),
                                viewModel: createTestViewModel()
                            )
                            .frame(width: 60, height: 60)
                            .onTapGesture {
                                animationManager.startLaserAnimation(for: cell, at: position, entryDirection: .down)
                            }
                        } else {
                            // Static fallback
                            ZStack {
                                Rectangle()
                                    .fill(Color.gray)
                                    .cornerRadius(5)
                                
                                Text("Cell \(index + 1)")
                                    .font(.caption)
                                    .foregroundColor(.white)
                            }
                            .frame(width: 60, height: 60)
                        }
                    }
                }
                .padding()
                
                // Test buttons
                VStack(spacing: 10) {
                    Button("Start All Idle Animations") {
                        for (index, cell) in testCells.enumerated() {
                            let position = Position(row: index, col: 0)
                            animationManager.startIdleAnimation(for: cell, at: position)
                        }
                    }
                    .padding()
                    .background(Color.blue)
                    .foregroundColor(.white)
                    .cornerRadius(8)
                    
                    Button("Trigger Laser Animation") {
                        let randomIndex = Int.random(in: 0..<testCells.count)
                        let cell = testCells[randomIndex]
                        let position = Position(row: randomIndex, col: 0)
                        animationManager.startLaserAnimation(for: cell, at: position, entryDirection: .down)
                        // TODO: fix entry direction to not default to "down"
                    }
                    .padding()
                    .background(Color.red)
                    .foregroundColor(.white)
                    .cornerRadius(8)
                    
                    Button("Clear All Animations") {
                        animationManager.cleanup()
                    }
                    .padding()
                    .background(Color.orange)
                    .foregroundColor(.white)
                    .cornerRadius(8)
                    
                    Button("Validate File Dimensions") {
                        showValidationView = true
                    }
                    .padding()
                    .background(Color.green)
                    .foregroundColor(.white)
                    .cornerRadius(8)
                }
                
                Spacer()
            }
            .navigationTitle("Animation Test")
            .navigationBarTitleDisplayMode(.inline)
            .sheet(isPresented: $showValidationView) {
                AnimationValidationView()
            }
        }
    }
    
    private var validationStatusSection: some View {
        VStack(spacing: 8) {
            HStack {
                Text("File Validation:")
                    .font(.subheadline)
                    .fontWeight(.medium)
                
                Spacer()
                
                if validator.validationResults.isEmpty {
                    Text("Not Checked")
                        .font(.caption)
                        .foregroundColor(.orange)
                } else {
                    let invalidCount = validator.getInvalidFiles().count
                    if invalidCount == 0 {
                        Text("✅ All Valid")
                            .font(.caption)
                            .foregroundColor(.green)
                    } else {
                        Text("❌ \(invalidCount) Issues")
                            .font(.caption)
                            .foregroundColor(.red)
                    }
                }
            }
            
            if !validator.validationResults.isEmpty {
                Text("Expected: 32x32 pixels")
                    .font(.caption2)
                    .foregroundColor(.secondary)
            }
        }
        .padding()
        .background(Color.gray.opacity(0.1))
        .cornerRadius(8)
    }
    
    private func createTestGridManager() -> UnifiedGridManager {
        return UnifiedGridManager(grid: [testCells])
    }
    
    private func createTestViewModel() -> UnifiedGameViewModel {
        return UnifiedGameViewModel(navigationCoordinator: NavigationCoordinator.shared)
    }
} 
 