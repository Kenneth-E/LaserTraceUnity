import SwiftUI

struct GameOverView: View {
    @ObservedObject var navigationCoordinator: NavigationCoordinator
    @ObservedObject var viewModel: UnifiedGameViewModel
    
    var body: some View {
        ZStack {
            // Background removed - using solid color instead
            Color.black
                .edgesIgnoringSafeArea(.all)
            
            VStack(spacing: 20) {
                Text("Game Over!")
                    .font(.custom("VCR OSD Mono", size: 48))
                    .foregroundColor(.red)
                    .shadow(color: .orange, radius: 2, x: 0, y: 0)
                
                Text("Final Score: \(viewModel.score)")
                    .font(.custom("VCR OSD Mono", size: 36))
                    .foregroundColor(.yellow)
                    .shadow(color: .orange, radius: 2, x: 0, y: 0)
                
                Text("Correct Answers: \(viewModel.correctAnswers)")
                    .font(.custom("VCR OSD Mono", size: 24))
                    .foregroundColor(.green)
                
                Text("Incorrect Answers: \(viewModel.incorrectAnswers)")
                    .font(.custom("VCR OSD Mono", size: 24))
                    .foregroundColor(.red)
                
                Text("Time: \(viewModel.timeElapsed)")
                    .font(.custom("VCR OSD Mono", size: 24))
                    .foregroundColor(.yellow)
                
                Button("Play Again") {
                    viewModel.startChallengeMode()
                    navigationCoordinator.currentView = .game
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
                
                Button("Main Menu") {
                    viewModel.endGame()
                    navigationCoordinator.currentView = .mainMenu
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
