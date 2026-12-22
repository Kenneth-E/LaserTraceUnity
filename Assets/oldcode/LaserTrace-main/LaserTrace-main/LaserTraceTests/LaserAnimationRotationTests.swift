//
//  LaserAnimationRotationTests.swift
//  LaserTraceTests
//
//  Unit tests for laser animation rotation calculations
//

import Testing
import SwiftUI
@testable import LaserTrace

struct LaserAnimationRotationTests {
    
    // MARK: - InBallPath Rotation Tests
    
    @Test("InBallPath - Right entry should have 0 degree rotation")
    func inBallPathRightEntry() {
        let rotation = getInBallPathRotation(entryDirection: .right)
        #expect(rotation.degrees == 0, "InBallPath with Right entry should have 0 degree rotation")
    }
    
    @Test("InBallPath - Left entry should have 180 degree rotation")
    func inBallPathLeftEntry() {
        let rotation = getInBallPathRotation(entryDirection: .left)
        #expect(rotation.degrees == 180, "InBallPath with Left entry should have 180 degree rotation")
    }
    
    @Test("InBallPath - Up entry should have 270 degree rotation")
    func inBallPathUpEntry() {
        let rotation = getInBallPathRotation(entryDirection: .up)
        #expect(rotation.degrees == 270, "InBallPath with Up entry should have 270 degree rotation")
    }
    
    @Test("InBallPath - Down entry should have 90 degree rotation")
    func inBallPathDownEntry() {
        let rotation = getInBallPathRotation(entryDirection: .down)
        #expect(rotation.degrees == 90, "InBallPath with Down entry should have 90 degree rotation")
    }
    
    // MARK: - Bumper Rotation Tests
    
    @Test("Bumper DownRight - Right entry should have 0 degree rotation")
    func bumperDownRightRightEntry() {
        let rotation = getBumperRotation(entryDirection: .right, orientation: .downRight)
        #expect(rotation.degrees == 0, "Bumper DownRight with Right entry should have 0 degree rotation")
    }
    
    @Test("Bumper DownRight - Left entry should have 180 degree rotation")
    func bumperDownRightLeftEntry() {
        let rotation = getBumperRotation(entryDirection: .left, orientation: .downRight)
        #expect(rotation.degrees == 180, "Bumper DownRight with Left entry should have 180 degree rotation")
    }
    
    @Test("Bumper DownRight - Up entry should have 90 degree rotation")
    func bumperDownRightUpEntry() {
        let rotation = getBumperRotation(entryDirection: .up, orientation: .downRight)
        #expect(rotation.degrees == 90, "Bumper DownRight with Up entry should have 90 degree rotation")
    }
    
    @Test("Bumper DownRight - Down entry should have 270 degree rotation")
    func bumperDownRightDownEntry() {
        let rotation = getBumperRotation(entryDirection: .down, orientation: .downRight)
        #expect(rotation.degrees == 270, "Bumper DownRight with Down entry should have 270 degree rotation")
    }
    
    @Test("Bumper UpRight - Right entry should have 180 degree rotation")
    func bumperUpRightRightEntry() {
        let rotation = getBumperRotation(entryDirection: .right, orientation: .upRight)
        #expect(rotation.degrees == 180, "Bumper UpRight with Right entry should have 180 degree rotation")
    }
    
    @Test("Bumper UpRight - Left entry should have 0 degree rotation")
    func bumperUpRightLeftEntry() {
        let rotation = getBumperRotation(entryDirection: .left, orientation: .upRight)
        #expect(rotation.degrees == 0, "Bumper UpRight with Left entry should have 0 degree rotation")
    }
    
    @Test("Bumper UpRight - Up entry should have 270 degree rotation")
    func bumperUpRightUpEntry() {
        let rotation = getBumperRotation(entryDirection: .up, orientation: .upRight)
        #expect(rotation.degrees == 270, "Bumper UpRight with Up entry should have 270 degree rotation")
    }
    
    @Test("Bumper UpRight - Down entry should have 270 degree rotation")
    func bumperUpRightDownEntry() {
        let rotation = getBumperRotation(entryDirection: .down, orientation: .upRight)
        #expect(rotation.degrees == 270, "Bumper UpRight with Down entry should have 270 degree rotation")
    }
    
    // MARK: - Edge Cell Rotation Tests
    
    @Test("Edge Cell - Right entry should have 0 degree rotation")
    func edgeCellRightEntry() {
        let rotation = getEdgeCellRotation(entryDirection: .right)
        #expect(rotation.degrees == 0, "Edge cell with Right entry should have 0 degree rotation")
    }
    
    @Test("Edge Cell - Left entry should have 180 degree rotation")
    func edgeCellLeftEntry() {
        let rotation = getEdgeCellRotation(entryDirection: .left)
        #expect(rotation.degrees == 180, "Edge cell with Left entry should have 180 degree rotation")
    }
    
    @Test("Edge Cell - Up entry should have 270 degree rotation")
    func edgeCellUpEntry() {
        let rotation = getEdgeCellRotation(entryDirection: .up)
        #expect(rotation.degrees == 270, "Edge cell with Up entry should have 270 degree rotation")
    }
    
    @Test("Edge Cell - Down entry should have 90 degree rotation")
    func edgeCellDownEntry() {
        let rotation = getEdgeCellRotation(entryDirection: .down)
        #expect(rotation.degrees == 90, "Edge cell with Down entry should have 90 degree rotation")
    }
    
    // MARK: - Activated Bumper Rotation Tests (same as Bumper)
    
    @Test("Activated Bumper DownRight - Right entry should have 0 degree rotation")
    func activatedBumperDownRightRightEntry() {
        let rotation = getActivatedBumperRotation(entryDirection: .right, orientation: .downRight)
        #expect(rotation.degrees == 0, "Activated Bumper DownRight with Right entry should have 0 degree rotation")
    }
    
    @Test("Activated Bumper DownRight - Left entry should have 180 degree rotation")
    func activatedBumperDownRightLeftEntry() {
        let rotation = getActivatedBumperRotation(entryDirection: .left, orientation: .downRight)
        #expect(rotation.degrees == 180, "Activated Bumper DownRight with Left entry should have 180 degree rotation")
    }
    
    // MARK: - Triangle Bumper Rotation Tests
    
    @Test("Triangle Bumper TopLeft - Right entry should have 270 degree rotation")
    func triangleBumperTopLeftRightEntry() {
        let rotation = getTriangleBumperRotation(entryDirection: .right, orientation: .topLeft)
        #expect(rotation.degrees == 270, "Triangle Bumper TopLeft with Right entry should have 270 degree rotation")
    }
    
    @Test("Triangle Bumper TopLeft - Left entry should have 90 degree rotation")
    func triangleBumperTopLeftLeftEntry() {
        let rotation = getTriangleBumperRotation(entryDirection: .left, orientation: .topLeft)
        #expect(rotation.degrees == 90, "Triangle Bumper TopLeft with Left entry should have 90 degree rotation")
    }
    
    @Test("Triangle Bumper TopLeft - Up entry should have 180 degree rotation")
    func triangleBumperTopLeftUpEntry() {
        let rotation = getTriangleBumperRotation(entryDirection: .up, orientation: .topLeft)
        #expect(rotation.degrees == 180, "Triangle Bumper TopLeft with Up entry should have 180 degree rotation")
    }
    
    @Test("Triangle Bumper TopLeft - Down entry should have 0 degree rotation")
    func triangleBumperTopLeftDownEntry() {
        let rotation = getTriangleBumperRotation(entryDirection: .down, orientation: .topLeft)
        #expect(rotation.degrees == 0, "Triangle Bumper TopLeft with Down entry should have 0 degree rotation")
    }
    
    @Test("Triangle Bumper TopRight - Right entry should have 0 degree rotation")
    func triangleBumperTopRightRightEntry() {
        let rotation = getTriangleBumperRotation(entryDirection: .right, orientation: .topRight)
        #expect(rotation.degrees == 0, "Triangle Bumper TopRight with Right entry should have 0 degree rotation")
    }
    
    @Test("Triangle Bumper TopRight - Up entry should have 270 degree rotation")
    func triangleBumperTopRightUpEntry() {
        let rotation = getTriangleBumperRotation(entryDirection: .up, orientation: .topRight)
        #expect(rotation.degrees == 270, "Triangle Bumper TopRight with Up entry should have 270 degree rotation")
    }
    
    @Test("Triangle Bumper BottomLeft - Down entry should have 180 degree rotation")
    func triangleBumperBottomLeftDownEntry() {
        let rotation = getTriangleBumperRotation(entryDirection: .down, orientation: .bottomLeft)
        #expect(rotation.degrees == 180, "Triangle Bumper BottomLeft with Down entry should have 180 degree rotation")
    }
    
    @Test("Triangle Bumper BottomRight - Down entry should have 270 degree rotation")
    func triangleBumperBottomRightDownEntry() {
        let rotation = getTriangleBumperRotation(entryDirection: .down, orientation: .bottomRight)
        #expect(rotation.degrees == 270, "Triangle Bumper BottomRight with Down entry should have 270 degree rotation")
    }
    
    // MARK: - Wall Rotation Tests
    
    @Test("Wall - Right entry should have 180 degree rotation")
    func wallRightEntry() {
        let rotation = getWallRotation(entryDirection: .right)
        #expect(rotation.degrees == 180, "Wall with Right entry should have 180 degree rotation")
    }
    
    @Test("Wall - Left entry should have 0 degree rotation")
    func wallLeftEntry() {
        let rotation = getWallRotation(entryDirection: .left)
        #expect(rotation.degrees == 0, "Wall with Left entry should have 0 degree rotation")
    }
    
    @Test("Wall - Up entry should have 90 degree rotation")
    func wallUpEntry() {
        let rotation = getWallRotation(entryDirection: .up)
        #expect(rotation.degrees == 90, "Wall with Up entry should have 90 degree rotation")
    }
    
    @Test("Wall - Down entry should have 270 degree rotation")
    func wallDownEntry() {
        let rotation = getWallRotation(entryDirection: .down)
        #expect(rotation.degrees == 270, "Wall with Down entry should have 270 degree rotation")
    }
    
    // MARK: - RotatorButton Rotation Tests
    
    @Test("RotatorButton - Right entry should have 0 degree rotation")
    func rotatorButtonRightEntry() {
        let rotation = getRotatorButtonRotation(entryDirection: .right)
        #expect(rotation.degrees == 0, "RotatorButton with Right entry should have 0 degree rotation")
    }
    
    @Test("RotatorButton - Left entry should have 180 degree rotation")
    func rotatorButtonLeftEntry() {
        let rotation = getRotatorButtonRotation(entryDirection: .left)
        #expect(rotation.degrees == 180, "RotatorButton with Left entry should have 180 degree rotation")
    }
    
    @Test("RotatorButton - Up entry should have 270 degree rotation")
    func rotatorButtonUpEntry() {
        let rotation = getRotatorButtonRotation(entryDirection: .up)
        #expect(rotation.degrees == 270, "RotatorButton with Up entry should have 270 degree rotation")
    }
    
    @Test("RotatorButton - Down entry should have 90 degree rotation")
    func rotatorButtonDownEntry() {
        let rotation = getRotatorButtonRotation(entryDirection: .down)
        #expect(rotation.degrees == 90, "RotatorButton with Down entry should have 90 degree rotation")
    }
    
    // MARK: - Splitter Rotation Tests
    
    @Test("Splitter Up - should have 0 degree rotation")
    func splitterUp() {
        let rotation = getSplitterRotation(orientation: .splitterUp)
        #expect(rotation.degrees == 0, "Splitter Up should have 0 degree rotation")
    }
    
    @Test("Splitter Down - should have 180 degree rotation")
    func splitterDown() {
        let rotation = getSplitterRotation(orientation: .splitterDown)
        #expect(rotation.degrees == 180, "Splitter Down should have 180 degree rotation")
    }
    
    @Test("Splitter Left - should have 270 degree rotation")
    func splitterLeft() {
        let rotation = getSplitterRotation(orientation: .splitterLeft)
        #expect(rotation.degrees == 270, "Splitter Left should have 270 degree rotation")
    }
    
    @Test("Splitter Right - should have 90 degree rotation")
    func splitterRight() {
        let rotation = getSplitterRotation(orientation: .splitterRight)
        #expect(rotation.degrees == 90, "Splitter Right should have 90 degree rotation")
    }
    
    // MARK: - Helper Functions
    
    private func getInBallPathRotation(entryDirection: Direction) -> Angle {
        switch entryDirection {
        case .right: return .degrees(0)
        case .left: return .degrees(180)
        case .up: return .degrees(270)
        case .down: return .degrees(90)
        default: return .degrees(0)
        }
    }
    
    private func getBumperRotation(entryDirection: Direction, orientation: GridOrientation) -> Angle {
        switch orientation {
        case .downRight:
            switch entryDirection {
            case .right: return .degrees(0)
            case .left: return .degrees(180)
            case .up: return .degrees(90)
            case .down: return .degrees(270)
            default: return .degrees(0)
            }
        case .upRight:
            switch entryDirection {
            case .right: return .degrees(180)
            case .left: return .degrees(0)
            case .up: return .degrees(270)
            case .down: return .degrees(270)
            default: return .degrees(0)
            }
        default:
            return .degrees(0)
        }
    }
    
    private func getEdgeCellRotation(entryDirection: Direction) -> Angle {
        switch entryDirection {
        case .right: return .degrees(0)
        case .left: return .degrees(180)
        case .up: return .degrees(270)
        case .down: return .degrees(90)
        default: return .degrees(0)
        }
    }
    
    private func getActivatedBumperRotation(entryDirection: Direction, orientation: GridOrientation) -> Angle {
        // ActivatedBumper uses the same rotation logic as Bumper
        return getBumperRotation(entryDirection: entryDirection, orientation: orientation)
    }
    
    private func getTriangleBumperRotation(entryDirection: Direction, orientation: GridOrientation) -> Angle {
        // Based on AnimatedCellView.swift for TriangleBumper
        switch orientation {
        case .topLeft:
            switch entryDirection {
            case .right: return .degrees(270)
            case .left: return .degrees(90)
            case .up: return .degrees(180)
            case .down: return .degrees(0)
            default: return .degrees(0)
            }
        case .topRight:
            switch entryDirection {
            case .right: return .degrees(0)
            case .left: return .degrees(180)
            case .up: return .degrees(270)
            case .down: return .degrees(90)
            default: return .degrees(0)
            }
        case .bottomLeft:
            switch entryDirection {
            case .right: return .degrees(90)
            case .left: return .degrees(270)
            case .up: return .degrees(0)
            case .down: return .degrees(180)
            default: return .degrees(0)
            }
        case .bottomRight:
            switch entryDirection {
            case .right: return .degrees(180)
            case .left: return .degrees(0)
            case .up: return .degrees(90)
            case .down: return .degrees(270)
            default: return .degrees(0)
            }
        default:
            return .degrees(0)
        }
    }
    
    private func getWallRotation(entryDirection: Direction) -> Angle {
        // Based on AnimatedCellView.swift for Wall
        switch entryDirection {
        case .right: return .degrees(180)
        case .left: return .degrees(0)
        case .up: return .degrees(90)
        case .down: return .degrees(270)
        default: return .degrees(0)
        }
    }
    
    private func getRotatorButtonRotation(entryDirection: Direction) -> Angle {
        // Based on AnimatedCellView.swift for RotatorButton
        switch entryDirection {
        case .right: return .degrees(0)
        case .left: return .degrees(180)
        case .up: return .degrees(270)
        case .down: return .degrees(90)
        default: return .degrees(0)
        }
    }
    
    private func getSplitterRotation(orientation: GridOrientation) -> Angle {
        // Based on AnimatedCellView.swift for Splitter
        switch orientation {
        case .splitterUp: return .degrees(0)
        case .splitterDown: return .degrees(180)
        case .splitterLeft: return .degrees(270)
        case .splitterRight: return .degrees(90)
        default: return .degrees(0)
        }
    }
}

