import SwiftUI

struct LevelEndView: View {
    @ObservedObject var navigationCoordinator: NavigationCoordinator
    @ObservedObject var viewModel: UnifiedGameViewModel
    
    // Cache the star count to prevent repeated calls
    private var starCount: Int {
        viewModel.getStarsForLevel(viewModel.currentLevelIndex)
    }
    
    var body: some View {
        ZStack {
            // Background removed - using solid color instead
            Color.black
                .edgesIgnoringSafeArea(.all)
            
            VStack(spacing: 20) {
                Text("Level Complete!")
                    .font(.custom("VCR OSD Mono", size: 48))
                    .foregroundColor(.green)
                    .shadow(color: .yellow, radius: 2, x: 0, y: 0)
                
                Text("Score: \(viewModel.score)")
                    .font(.custom("VCR OSD Mono", size: 36))
                    .foregroundColor(.yellow)
                    .shadow(color: .orange, radius: 2, x: 0, y: 0)
                
                // Stars display with cached star count
                StarsDisplayView(starCount: starCount)
                    .padding(.vertical, 5)
                
                Text("Time: \(viewModel.timeElapsed)")
                    .font(.custom("VCR OSD Mono", size: 24))
                    .foregroundColor(.yellow)
                
                Button("Next Level") {
                    DispatchQueue.main.async {
                        viewModel.continueToNextLevel()
                        navigationCoordinator.currentView = .game
                    }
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
                
                Button("Level Selection") {
                    DispatchQueue.main.async {
                        viewModel.endGame()
                        navigationCoordinator.currentView = .levelSelection
                    }
                }
                .font(.custom("VCR OSD Mono", size: 24))
                .foregroundColor(.white)
                .padding()
                .background(
                    RoundedRectangle(cornerRadius: 10)
                        .fill(Color.red)
                        .shadow(color: .black, radius: 2)
                        .overlay(
                            RoundedRectangle(cornerRadius: 10)
                                .stroke(Color.white, lineWidth: 2)
                        )
                )
            }
            .padding()
        }
    }
}

// Separate view for stars to reduce reactive dependencies
struct StarsDisplayView: View {
    let starCount: Int
    
    var body: some View {
        HStack(spacing: 2) {
            ForEach(0..<3) { index in
                Image(systemName: index < starCount ? "star.fill" : "star")
                    .foregroundColor(index < starCount ? .yellow : .gray)
                    .font(.system(size: 32))
            }
        }
    }
} 
 
