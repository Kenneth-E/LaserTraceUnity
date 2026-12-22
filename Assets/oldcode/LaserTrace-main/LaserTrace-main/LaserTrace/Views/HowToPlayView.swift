import SwiftUI

@available(iOS 16.0, *)
struct HowToPlayView: View {
    @ObservedObject var navigationCoordinator: NavigationCoordinator
    
    var body: some View {
        ZStack {
            // Background removed - using solid color instead
            Color.black
                .edgesIgnoringSafeArea(.all)
            
            ScrollView {
                VStack(spacing: 20) {
                    Text("How to Play")
                        .font(.custom("VCR OSD Mono", size: 48))
                        .foregroundColor(.white)
                        .shadow(color: .blue, radius: 2, x: 0, y: 0)
                        .frame(maxWidth: .infinity, alignment: .center)
                        .padding(.top, 50)
                    
                    VStack(alignment: .leading, spacing: 20) {
                        HStack(alignment: .top) {
                            Text("1. Select Cells")
                                .font(.custom("VCR OSD Mono", size: 24))
                                .foregroundColor(.white)
                                .fixedSize(horizontal: false, vertical: true)
                            
                            Spacer()
                        }
                        
                        Text("Tap on grid cells to select them. Selected cells will be highlighted in blue.")
                            .font(.custom("VCR OSD Mono", size: 16))
                            .foregroundColor(.white)
                            .padding(.leading)
                            .fixedSize(horizontal: false, vertical: true)
                            .lineLimit(nil)
                        
                        HStack(alignment: .top) {
                            Text("2. Understand the Goal")
                                .font(.custom("VCR OSD Mono", size: 24))
                                .foregroundColor(.white)
                                .fixedSize(horizontal: false, vertical: true)
                            
                            Spacer()
                        }
                        
                        Text("Your goal is to select cells that, when connected, form a path from the entry point (green) to the exit point (red).")
                            .font(.custom("VCR OSD Mono", size: 16))
                            .foregroundColor(.white)
                            .padding(.leading)
                            .fixedSize(horizontal: false, vertical: true)
                            .lineLimit(nil)
                        
                        HStack(alignment: .top) {
                            Text("3. Learn the Elements")
                                .font(.custom("VCR OSD Mono", size: 24))
                                .foregroundColor(.white)
                                .fixedSize(horizontal: false, vertical: true)
                            
                            Spacer()
                        }
                        
                        Text("Different grid elements affect the laser path: Bumpers reflect, tunnels pass through, teleporters connect to matching pairs, and more!")
                            .font(.custom("VCR OSD Mono", size: 16))
                            .foregroundColor(.white)
                            .padding(.leading)
                            .fixedSize(horizontal: false, vertical: true)
                            .lineLimit(nil)
                        
                        HStack(alignment: .top) {
                            Text("4. Confirm Your Answer")
                                .font(.custom("VCR OSD Mono", size: 24))
                                .foregroundColor(.white)
                                .fixedSize(horizontal: false, vertical: true)
                            
                            Spacer()
                        }
                        
                        Text("Once you've selected your path, tap 'Confirm Selection' to see if your answer is correct. The laser will animate through your selected path.")
                            .font(.custom("VCR OSD Mono", size: 16))
                            .foregroundColor(.white)
                            .padding(.leading)
                            .fixedSize(horizontal: false, vertical: true)
                            .lineLimit(nil)
                        
                        HStack(alignment: .top) {
                            Text("5. Complete the Level")
                                .font(.custom("VCR OSD Mono", size: 24))
                                .foregroundColor(.white)
                                .fixedSize(horizontal: false, vertical: true)
                            
                            Spacer()
                        }
                        
                        Text("Complete levels by selecting correct answers in a timely manner to unlock new levels and earn stars!")
                            .font(.custom("VCR OSD Mono", size: 16))
                            .foregroundColor(.white)
                            .padding(.leading)
                            .fixedSize(horizontal: false, vertical: true)
                            .lineLimit(nil)
                    }
                    
                    Button("Back to Main Menu") {
                        navigationCoordinator.navigate(to: .mainMenu)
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
                    .frame(maxWidth: .infinity, alignment: .center)
                    .padding(.top, 30)
                    .padding(.bottom, 50)
                }
                .padding(.horizontal, 24)
                .padding(.vertical, 16)
                .frame(maxWidth: .infinity)
            }
            .safeAreaInset(edge: .bottom) {
                Color.clear.frame(height: 1)
            }
        }
    }
} 
