import SwiftUI

/// Simple transition overlay to provide visual feedback during sublevel transitions
struct TransitionOverlayView: View {
    @Binding var isVisible: Bool
    
    var body: some View {
        if isVisible {
            ZStack {
                // Semi-transparent background
                Color.black.opacity(0.3)
                    .ignoresSafeArea()
                
                // Loading indicator
                VStack(spacing: 16) {
                    ProgressView()
                        .scaleEffect(1.5)
                        .progressViewStyle(CircularProgressViewStyle(tint: .white))
                    
                    Text("Loading...")
                        .font(.headline)
                        .foregroundColor(.white)
                        .shadow(radius: 2)
                }
                .padding(24)
                .background(
                    RoundedRectangle(cornerRadius: 16)
                        .fill(Color.black.opacity(0.7))
                )
            }
            .transition(.opacity)
            .animation(.easeInOut(duration: 0.2), value: isVisible)
        }
    }
}

#Preview {
    TransitionOverlayView(isVisible: .constant(true))
}
