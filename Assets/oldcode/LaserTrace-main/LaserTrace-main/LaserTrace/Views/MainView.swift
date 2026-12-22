import SwiftUI
import Foundation


struct MainView: View {
    @ObservedObject private var navigationCoordinator = NavigationCoordinator.shared
    @StateObject private var viewModel = UnifiedGameViewModel(navigationCoordinator: NavigationCoordinator.shared)
    
    var body: some View {
        ZStack {
            // Background removed - using solid color instead
            Color.black
                .edgesIgnoringSafeArea(.all)
            
            NavigationStack {
                switch navigationCoordinator.currentView {
                case .mainMenu:
                    MainMenuView(navigationCoordinator: navigationCoordinator)
                case .levelSelection:
                    LevelSelectionView(navigationCoordinator: navigationCoordinator, viewModel: viewModel)
                case .game:
                    UnifiedGridView_Optimized(viewModel: viewModel, navigationCoordinator: navigationCoordinator)
                case .gameOver:
                    GameOverView(navigationCoordinator: navigationCoordinator, viewModel: viewModel)
                case .levelEnd:
                    LevelEndView(navigationCoordinator: navigationCoordinator, viewModel: viewModel)
                case .challengeMode:
                    if viewModel.isChallengeMode {
                    UnifiedGridView_Optimized(viewModel: viewModel, navigationCoordinator: navigationCoordinator)
                        .onAppear {
                            viewModel.startChallengeMode()
                            }
                    } else {
                        VStack {
                            Text("Loading Challenge Mode...")
                                .font(.custom("VCR OSD Mono", size: 24))
                                .foregroundColor(.white)
                        }
                        }
                case .manualGame:
                    if viewModel.gridManager != nil {
                    UnifiedGridView_Optimized(viewModel: viewModel, navigationCoordinator: navigationCoordinator)
                    } else {
                        VStack {
                            Text("Loading Manual Game...")
                                .font(.custom("VCR OSD Mono", size: 24))
                                .foregroundColor(.white)
                        }
                    }
                case .howToPlay:  // Currently unused
                    HowToPlayView(navigationCoordinator: navigationCoordinator)
                }
            }
        }
        .animation(.easeInOut, value: navigationCoordinator.currentView)
        .onAppear {
            // Preload all necessary videos
            MediaWebViewCache.shared.preloadBackgroundMedia(named: "Background_Menu")
            MediaWebViewCache.shared.preloadBackgroundMedia(named: "Background_Gameplay")
            MediaWebViewCache.shared.preloadMedia(named: "Teleporter_One")
        }
    }
}

struct MainMenuView: View {
    @ObservedObject var navigationCoordinator: NavigationCoordinator
    @State private var showSettings = false
    
    var body: some View {
        ZStack {
            // Background removed - using solid color instead
            Color.black
                .edgesIgnoringSafeArea(.all)
            
            // Menu buttons and logo
            VStack(spacing: 30) {
                
                // Logo image
                Image("Logo")
                    .resizable()
                    .scaledToFit()
                    .padding(.top, 50)
                
                Spacer()
                
                Button("Play Game") {
                    navigationCoordinator.navigate(to: .levelSelection)
                }
                .font(.custom("VCR OSD Mono", size: 24))
                .foregroundColor(.white)
                .padding()
                .background(
                    RoundedRectangle(cornerRadius: 10)
                        .fill(Color.blue)
                        .shadow(color: .black, radius: 2)
                        .overlay(
                            RoundedRectangle(cornerRadius: 10)
                                .stroke(Color.white, lineWidth: 2)
                        )
                )
                
                
                Spacer()
            }
            .padding(.bottom, 50)
            
            // Settings button in bottom right
            VStack {
                Spacer()
                HStack {
                    Spacer()
                    Button(action: { showSettings = true }) {
                        Image(systemName: "gear")
                            .font(.system(size: 30))
                            .foregroundColor(.white)
                            .padding()
                            .background(
                                Circle()
                                    .fill(Color.blue.opacity(0.7))
                                    .shadow(color: .black, radius: 2)
                            )
                    }
                    .padding()
                }
            }
        }
        .sheet(isPresented: $showSettings) {
            SettingsView()
        }
    }
}

struct SettingsView: View {
    @Environment(\.dismiss) var dismiss
    @ObservedObject private var settingsManager = SettingsManager.shared
    
    var body: some View {
        NavigationView {
            Form {
                Section(header: Text("Audio")) {
                    HStack {
                        Image(systemName: "speaker.fill")
                        Slider(value: $settingsManager.volume, in: 0...1)
                        Image(systemName: "speaker.wave.3.fill")
                    }
                }
                
                Section(header: Text("Visuals")) {
                    Toggle("Enable Cell Animations", isOn: $settingsManager.animationsEnabled)
                    Toggle("Laser Animations Only", isOn: $settingsManager.laserOnlyMode)
                        .foregroundColor(.blue)
                }
                
                Section(header: Text("Debug Mode")) {
                    Toggle("Enable Debug Mode", isOn: $settingsManager.debugModeEnabled)
                        .foregroundColor(.orange)
                    
                    Toggle("Unlock All Levels", isOn: $settingsManager.unlockAllLevels)
                        .foregroundColor(.red)
                    
                    if settingsManager.debugModeEnabled {
                        Toggle("Show Debug Overlays", isOn: $settingsManager.debugOverlaysEnabled)
                            .foregroundColor(.orange)
                        
                        Toggle("Synth Sound Debug", isOn: $settingsManager.synthDebugEnabled)
                            .foregroundColor(.green)
                        
                        Toggle("Haptics Debug", isOn: $settingsManager.hapticsDebugEnabled)
                            .foregroundColor(.purple)
                    }
                }
                
                Section(header: Text("Reset")) {
                    Button("Reset to Defaults") {
                        settingsManager.resetToDefaults()
                    }
                    .foregroundColor(.red)
                }
            }
            .navigationTitle("Settings")
            .navigationBarTitleDisplayMode(.inline)
            .toolbar {
                ToolbarItem(placement: .navigationBarTrailing) {
                    Button("Done") {
                        dismiss()
                    }
                }
            }
        }
    }
}

#Preview {
    MainView()
}
