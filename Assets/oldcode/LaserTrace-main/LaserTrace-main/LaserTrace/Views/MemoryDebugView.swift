import SwiftUI

struct MemoryDebugView: View {
    @ObservedObject var viewModel: UnifiedGameViewModel
    @State private var memoryReport: String = ""
    @State private var isTracking = false
    @State private var updateTimer: Timer?
    
    var body: some View {
        VStack(spacing: 20) {
            Text("Memory Debug View")
                .font(.custom("VCR OSD Mono", size: 24))
                .foregroundColor(.white)
            
            // Memory Pressure Indicator
            HStack {
                Text("Memory Pressure:")
                    .font(.custom("VCR OSD Mono", size: 16))
                    .foregroundColor(.white)
                
//                Text(viewModel.getMemoryPressure())
//                    .font(.custom("VCR OSD Mono", size: 16))
//                    .foregroundColor(memoryPressureColor)
//                    .padding(.horizontal, 8)
//                    .padding(.vertical, 4)
//                    .background(memoryPressureColor.opacity(0.3))
//                    .cornerRadius(4)
            }
            
            // Control Buttons
            HStack(spacing: 20) {
                Button(isTracking ? "Stop Tracking" : "Start Tracking") {
                    if isTracking {
                        stopTracking()
                    } else {
                        startTracking()
                    }
                }
                .font(.custom("VCR OSD Mono", size: 14))
                .foregroundColor(.white)
                .padding()
                .background(isTracking ? Color.red : Color.green)
                .cornerRadius(8)
                
                Button("Generate Report") {
                    generateReport()
                }
                .font(.custom("VCR OSD Mono", size: 14))
                .foregroundColor(.white)
                .padding()
                .background(Color.blue)
                .cornerRadius(8)
            }
            
            // Memory Report Display
            ScrollView {
                Text(memoryReport)
                    .font(.custom("VCR OSD Mono", size: 12))
                    .foregroundColor(.white)
                    .padding()
                    .background(Color.black.opacity(0.8))
                    .cornerRadius(8)
            }
            .frame(maxHeight: 400)
        }
        .padding()
        .background(Color.black.opacity(0.9))
        .cornerRadius(12)
    }
    
    private var memoryPressureColor: Color {
//        switch viewModel.getMemoryPressure() {
//        case "Low": return .green
//        case "Medium": return .yellow
//        case "High": return .orange
//        case "Critical": return .red
//        default: return .gray
//        }
        return .gray
    }
    
    private func startTracking() {
        isTracking = true
        MemoryTracker.shared.startTracking()
        
        // Start periodic updates
        updateTimer = Timer.scheduledTimer(withTimeInterval: 2.0, repeats: true) { _ in
            generateReport()
        }
    }
    
    private func stopTracking() {
        isTracking = false
        MemoryTracker.shared.stopTracking()
        updateTimer?.invalidate()
        updateTimer = nil
    }
    
    private func generateReport() {
        // memoryReport = viewModel.generateMemoryReport()
    }
}

// MARK: - Memory Debug Overlay
struct MemoryDebugOverlay: View {
    @ObservedObject var viewModel: UnifiedGameViewModel
    @State private var showDebugView = false
    
    var body: some View {
        ZStack {
            // Main content
            Color.clear
            
            // Debug button
            VStack {
                HStack {
                    Spacer()
                    Button("🧠") {
                        showDebugView.toggle()
                    }
                    .font(.custom("VCR OSD Mono", size: 24))
                    .foregroundColor(.white)
                    .padding()
                    .background(Color.black.opacity(0.7))
                    .cornerRadius(20)
                    .padding()
                }
                Spacer()
            }
            
            // Debug view overlay
            if showDebugView {
                Color.black.opacity(0.5)
                    .ignoresSafeArea()
                
                MemoryDebugView(viewModel: viewModel)
                    .padding()
            }
        }
        .onTapGesture {
            if showDebugView {
                showDebugView = false
            }
        }
    }
} 
