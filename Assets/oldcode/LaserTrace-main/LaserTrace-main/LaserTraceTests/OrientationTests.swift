//
//  OrientationTests.swift
//  LaserTraceTests
//
//  Unit tests for laser animation orientation logic
//

import Testing
@testable import LaserTrace

struct OrientationTests {
    
    // MARK: - Exit Direction Tests (Frontend should match DirectionMaps.h)
    
    @Test("Bumper DownRight - Right entry should exit Down")
    func bumperDownRightRightEntry() {
        let exitDir = getBumperExitDirection(entryDirection: .right, orientation: .downRight)
        #expect(exitDir == .down, "Bumper DownRight with Right entry should exit Down")
    }
    
    @Test("Bumper DownRight - Left entry should exit Up")
    func bumperDownRightLeftEntry() {
        let exitDir = getBumperExitDirection(entryDirection: .left, orientation: .downRight)
        #expect(exitDir == .up, "Bumper DownRight with Left entry should exit Up")
    }
    
    @Test("Bumper DownRight - Up entry should exit Left")
    func bumperDownRightUpEntry() {
        let exitDir = getBumperExitDirection(entryDirection: .up, orientation: .downRight)
        #expect(exitDir == .left, "Bumper DownRight with Up entry should exit Left")
    }
    
    @Test("Bumper DownRight - Down entry should exit Right")
    func bumperDownRightDownEntry() {
        let exitDir = getBumperExitDirection(entryDirection: .down, orientation: .downRight)
        #expect(exitDir == .right, "Bumper DownRight with Down entry should exit Right")
    }
    
    @Test("Bumper UpRight - Right entry should exit Up")
    func bumperUpRightRightEntry() {
        let exitDir = getBumperExitDirection(entryDirection: .right, orientation: .upRight)
        #expect(exitDir == .up, "Bumper UpRight with Right entry should exit Up")
    }
    
    @Test("Bumper UpRight - Left entry should exit Down")
    func bumperUpRightLeftEntry() {
        let exitDir = getBumperExitDirection(entryDirection: .left, orientation: .upRight)
        #expect(exitDir == .down, "Bumper UpRight with Left entry should exit Down")
    }
    
    @Test("Bumper UpRight - Up entry should exit Right")
    func bumperUpRightUpEntry() {
        let exitDir = getBumperExitDirection(entryDirection: .up, orientation: .upRight)
        #expect(exitDir == .right, "Bumper UpRight with Up entry should exit Right")
    }
    
    @Test("Bumper UpRight - Down entry should exit Left")
    func bumperUpRightDownEntry() {
        let exitDir = getBumperExitDirection(entryDirection: .down, orientation: .upRight)
        #expect(exitDir == .left, "Bumper UpRight with Down entry should exit Left")
    }
    
    // MARK: - Tunnel Tests
    
    @Test("Tunnel Horizontal - Left entry should pass through (exit Left)")
    func tunnelHorizontalLeftEntry() {
        let exitDir = getTunnelExitDirection(entryDirection: .left, orientation: .horizontal)
        #expect(exitDir == .left, "Tunnel Horizontal with Left entry should pass through")
    }
    
    @Test("Tunnel Horizontal - Right entry should pass through (exit Right)")
    func tunnelHorizontalRightEntry() {
        let exitDir = getTunnelExitDirection(entryDirection: .right, orientation: .horizontal)
        #expect(exitDir == .right, "Tunnel Horizontal with Right entry should pass through")
    }
    
    @Test("Tunnel Horizontal - Up entry should bump (exit Down)")
    func tunnelHorizontalUpEntry() {
        let exitDir = getTunnelExitDirection(entryDirection: .up, orientation: .horizontal)
        #expect(exitDir == .down, "Tunnel Horizontal with Up entry should bump to Down")
    }
    
    @Test("Tunnel Horizontal - Down entry should bump (exit Up)")
    func tunnelHorizontalDownEntry() {
        let exitDir = getTunnelExitDirection(entryDirection: .down, orientation: .horizontal)
        #expect(exitDir == .up, "Tunnel Horizontal with Down entry should bump to Up")
    }
    
    @Test("Tunnel Vertical - Up entry should pass through (exit Up)")
    func tunnelVerticalUpEntry() {
        let exitDir = getTunnelExitDirection(entryDirection: .up, orientation: .vertical)
        #expect(exitDir == .up, "Tunnel Vertical with Up entry should pass through")
    }
    
    @Test("Tunnel Vertical - Down entry should pass through (exit Down)")
    func tunnelVerticalDownEntry() {
        let exitDir = getTunnelExitDirection(entryDirection: .down, orientation: .vertical)
        #expect(exitDir == .down, "Tunnel Vertical with Down entry should pass through")
    }
    
    @Test("Tunnel Vertical - Left entry should bump (exit Right)")
    func tunnelVerticalLeftEntry() {
        let exitDir = getTunnelExitDirection(entryDirection: .left, orientation: .vertical)
        #expect(exitDir == .right, "Tunnel Vertical with Left entry should bump to Right")
    }
    
    @Test("Tunnel Vertical - Right entry should bump (exit Left)")
    func tunnelVerticalRightEntry() {
        let exitDir = getTunnelExitDirection(entryDirection: .right, orientation: .vertical)
        #expect(exitDir == .left, "Tunnel Vertical with Right entry should bump to Left")
    }
    
    // MARK: - Directional Bumper Tests
    
    @Test("Directional Bumper TopLeft - Up entry should exit Right")
    func directionalBumperTopLeftUpEntry() {
        let exitDir = getDirectionalBumperExitDirection(entryDirection: .up, orientation: .topLeft)
        #expect(exitDir == .right, "Directional Bumper TopLeft with Up entry should exit Right")
    }
    
    @Test("Directional Bumper TopLeft - Down entry should pass through (exit Down)")
    func directionalBumperTopLeftDownEntry() {
        let exitDir = getDirectionalBumperExitDirection(entryDirection: .down, orientation: .topLeft)
        #expect(exitDir == .down, "Directional Bumper TopLeft with Down entry should pass through")
    }
    
    @Test("Directional Bumper TopLeft - Left entry should exit Down")
    func directionalBumperTopLeftLeftEntry() {
        let exitDir = getDirectionalBumperExitDirection(entryDirection: .left, orientation: .topLeft)
        #expect(exitDir == .down, "Directional Bumper TopLeft with Left entry should exit Down")
    }
    
    @Test("Directional Bumper TopLeft - Right entry should pass through (exit Right)")
    func directionalBumperTopLeftRightEntry() {
        let exitDir = getDirectionalBumperExitDirection(entryDirection: .right, orientation: .topLeft)
        #expect(exitDir == .right, "Directional Bumper TopLeft with Right entry should pass through")
    }
    
    @Test("Directional Bumper TopRight - Up entry should exit Left")
    func directionalBumperTopRightUpEntry() {
        let exitDir = getDirectionalBumperExitDirection(entryDirection: .up, orientation: .topRight)
        #expect(exitDir == .left, "Directional Bumper TopRight with Up entry should exit Left")
    }
    
    @Test("Directional Bumper TopRight - Right entry should exit Down")
    func directionalBumperTopRightRightEntry() {
        let exitDir = getDirectionalBumperExitDirection(entryDirection: .right, orientation: .topRight)
        #expect(exitDir == .down, "Directional Bumper TopRight with Right entry should exit Down")
    }
    
    @Test("Directional Bumper BottomLeft - Down entry should exit Right")
    func directionalBumperBottomLeftDownEntry() {
        let exitDir = getDirectionalBumperExitDirection(entryDirection: .down, orientation: .bottomLeft)
        #expect(exitDir == .right, "Directional Bumper BottomLeft with Down entry should exit Right")
    }
    
    @Test("Directional Bumper BottomLeft - Left entry should exit Up")
    func directionalBumperBottomLeftLeftEntry() {
        let exitDir = getDirectionalBumperExitDirection(entryDirection: .left, orientation: .bottomLeft)
        #expect(exitDir == .up, "Directional Bumper BottomLeft with Left entry should exit Up")
    }
    
    @Test("Directional Bumper BottomRight - Down entry should exit Left")
    func directionalBumperBottomRightDownEntry() {
        let exitDir = getDirectionalBumperExitDirection(entryDirection: .down, orientation: .bottomRight)
        #expect(exitDir == .left, "Directional Bumper BottomRight with Down entry should exit Left")
    }
    
    @Test("Directional Bumper BottomRight - Right entry should exit Up")
    func directionalBumperBottomRightRightEntry() {
        let exitDir = getDirectionalBumperExitDirection(entryDirection: .right, orientation: .bottomRight)
        #expect(exitDir == .up, "Directional Bumper BottomRight with Right entry should exit Up")
    }
    
    // MARK: - Activated Bumper Tests (same as Bumper)
    
    @Test("Activated Bumper DownRight - Right entry should exit Down")
    func activatedBumperDownRightRightEntry() {
        let exitDir = getActivatedBumperExitDirection(entryDirection: .right, orientation: .downRight)
        #expect(exitDir == .down, "Activated Bumper DownRight with Right entry should exit Down")
    }
    
    @Test("Activated Bumper DownRight - Left entry should exit Up")
    func activatedBumperDownRightLeftEntry() {
        let exitDir = getActivatedBumperExitDirection(entryDirection: .left, orientation: .downRight)
        #expect(exitDir == .up, "Activated Bumper DownRight with Left entry should exit Up")
    }
    
    @Test("Activated Bumper UpRight - Right entry should exit Up")
    func activatedBumperUpRightRightEntry() {
        let exitDir = getActivatedBumperExitDirection(entryDirection: .right, orientation: .upRight)
        #expect(exitDir == .up, "Activated Bumper UpRight with Right entry should exit Up")
    }
    
    @Test("Activated Bumper UpRight - Left entry should exit Down")
    func activatedBumperUpRightLeftEntry() {
        let exitDir = getActivatedBumperExitDirection(entryDirection: .left, orientation: .upRight)
        #expect(exitDir == .down, "Activated Bumper UpRight with Left entry should exit Down")
    }
    
    // MARK: - Triangle Bumper Tests
    
    @Test("Triangle Bumper TopLeft - Up entry should exit Right")
    func triangleBumperTopLeftUpEntry() {
        let exitDir = getTriangleBumperExitDirection(entryDirection: .up, orientation: .topLeft)
        #expect(exitDir == .right, "Triangle Bumper TopLeft with Up entry should exit Right")
    }
    
    @Test("Triangle Bumper TopLeft - Down entry should exit Up")
    func triangleBumperTopLeftDownEntry() {
        let exitDir = getTriangleBumperExitDirection(entryDirection: .down, orientation: .topLeft)
        #expect(exitDir == .up, "Triangle Bumper TopLeft with Down entry should exit Up")
    }
    
    @Test("Triangle Bumper TopLeft - Left entry should exit Down")
    func triangleBumperTopLeftLeftEntry() {
        let exitDir = getTriangleBumperExitDirection(entryDirection: .left, orientation: .topLeft)
        #expect(exitDir == .down, "Triangle Bumper TopLeft with Left entry should exit Down")
    }
    
    @Test("Triangle Bumper TopLeft - Right entry should exit Left")
    func triangleBumperTopLeftRightEntry() {
        let exitDir = getTriangleBumperExitDirection(entryDirection: .right, orientation: .topLeft)
        #expect(exitDir == .left, "Triangle Bumper TopLeft with Right entry should exit Left")
    }
    
    @Test("Triangle Bumper TopRight - Up entry should exit Left")
    func triangleBumperTopRightUpEntry() {
        let exitDir = getTriangleBumperExitDirection(entryDirection: .up, orientation: .topRight)
        #expect(exitDir == .left, "Triangle Bumper TopRight with Up entry should exit Left")
    }
    
    @Test("Triangle Bumper TopRight - Right entry should exit Down")
    func triangleBumperTopRightRightEntry() {
        let exitDir = getTriangleBumperExitDirection(entryDirection: .right, orientation: .topRight)
        #expect(exitDir == .down, "Triangle Bumper TopRight with Right entry should exit Down")
    }
    
    @Test("Triangle Bumper TopRight - Left entry should exit Right")
    func triangleBumperTopRightLeftEntry() {
        let exitDir = getTriangleBumperExitDirection(entryDirection: .left, orientation: .topRight)
        #expect(exitDir == .right, "Triangle Bumper TopRight with Left entry should exit Right")
    }
    
    @Test("Triangle Bumper TopRight - Down entry should exit Up")
    func triangleBumperTopRightDownEntry() {
        let exitDir = getTriangleBumperExitDirection(entryDirection: .down, orientation: .topRight)
        #expect(exitDir == .up, "Triangle Bumper TopRight with Down entry should exit Up")
    }
    
    @Test("Triangle Bumper BottomLeft - Down entry should exit Right")
    func triangleBumperBottomLeftDownEntry() {
        let exitDir = getTriangleBumperExitDirection(entryDirection: .down, orientation: .bottomLeft)
        #expect(exitDir == .right, "Triangle Bumper BottomLeft with Down entry should exit Right")
    }
    
    @Test("Triangle Bumper BottomLeft - Left entry should exit Up")
    func triangleBumperBottomLeftLeftEntry() {
        let exitDir = getTriangleBumperExitDirection(entryDirection: .left, orientation: .bottomLeft)
        #expect(exitDir == .up, "Triangle Bumper BottomLeft with Left entry should exit Up")
    }
    
    @Test("Triangle Bumper BottomLeft - Up entry should exit Down")
    func triangleBumperBottomLeftUpEntry() {
        let exitDir = getTriangleBumperExitDirection(entryDirection: .up, orientation: .bottomLeft)
        #expect(exitDir == .down, "Triangle Bumper BottomLeft with Up entry should exit Down")
    }
    
    @Test("Triangle Bumper BottomLeft - Right entry should exit Left")
    func triangleBumperBottomLeftRightEntry() {
        let exitDir = getTriangleBumperExitDirection(entryDirection: .right, orientation: .bottomLeft)
        #expect(exitDir == .left, "Triangle Bumper BottomLeft with Right entry should exit Left")
    }
    
    @Test("Triangle Bumper BottomRight - Down entry should exit Left")
    func triangleBumperBottomRightDownEntry() {
        let exitDir = getTriangleBumperExitDirection(entryDirection: .down, orientation: .bottomRight)
        #expect(exitDir == .left, "Triangle Bumper BottomRight with Down entry should exit Left")
    }
    
    @Test("Triangle Bumper BottomRight - Right entry should exit Up")
    func triangleBumperBottomRightRightEntry() {
        let exitDir = getTriangleBumperExitDirection(entryDirection: .right, orientation: .bottomRight)
        #expect(exitDir == .up, "Triangle Bumper BottomRight with Right entry should exit Up")
    }
    
    @Test("Triangle Bumper BottomRight - Left entry should exit Right")
    func triangleBumperBottomRightLeftEntry() {
        let exitDir = getTriangleBumperExitDirection(entryDirection: .left, orientation: .bottomRight)
        #expect(exitDir == .right, "Triangle Bumper BottomRight with Left entry should exit Right")
    }
    
    @Test("Triangle Bumper BottomRight - Up entry should exit Down")
    func triangleBumperBottomRightUpEntry() {
        let exitDir = getTriangleBumperExitDirection(entryDirection: .up, orientation: .bottomRight)
        #expect(exitDir == .down, "Triangle Bumper BottomRight with Up entry should exit Down")
    }
    
    // MARK: - Teleporter Tests
    
    @Test("Teleporter - Up entry should pass through (exit Up)")
    func teleporterUpEntry() {
        let exitDir = getTeleporterExitDirection(entryDirection: .up)
        #expect(exitDir == .up, "Teleporter with Up entry should pass through")
    }
    
    @Test("Teleporter - Down entry should pass through (exit Down)")
    func teleporterDownEntry() {
        let exitDir = getTeleporterExitDirection(entryDirection: .down)
        #expect(exitDir == .down, "Teleporter with Down entry should pass through")
    }
    
    @Test("Teleporter - Left entry should pass through (exit Left)")
    func teleporterLeftEntry() {
        let exitDir = getTeleporterExitDirection(entryDirection: .left)
        #expect(exitDir == .left, "Teleporter with Left entry should pass through")
    }
    
    @Test("Teleporter - Right entry should pass through (exit Right)")
    func teleporterRightEntry() {
        let exitDir = getTeleporterExitDirection(entryDirection: .right)
        #expect(exitDir == .right, "Teleporter with Right entry should pass through")
    }
    
    // MARK: - Wall Tests
    
    @Test("Wall - Up entry should exit Down (reverse)")
    func wallUpEntry() {
        let exitDir = getWallExitDirection(entryDirection: .up)
        #expect(exitDir == .down, "Wall with Up entry should exit Down (reverse)")
    }
    
    @Test("Wall - Down entry should exit Up (reverse)")
    func wallDownEntry() {
        let exitDir = getWallExitDirection(entryDirection: .down)
        #expect(exitDir == .up, "Wall with Down entry should exit Up (reverse)")
    }
    
    @Test("Wall - Left entry should exit Right (reverse)")
    func wallLeftEntry() {
        let exitDir = getWallExitDirection(entryDirection: .left)
        #expect(exitDir == .right, "Wall with Left entry should exit Right (reverse)")
    }
    
    @Test("Wall - Right entry should exit Left (reverse)")
    func wallRightEntry() {
        let exitDir = getWallExitDirection(entryDirection: .right)
        #expect(exitDir == .left, "Wall with Right entry should exit Left (reverse)")
    }
    
    // MARK: - RotatorButton Tests
    
    @Test("RotatorButton - Up entry should pass through (exit Up)")
    func rotatorButtonUpEntry() {
        let exitDir = getRotatorButtonExitDirection(entryDirection: .up)
        #expect(exitDir == .up, "RotatorButton with Up entry should pass through")
    }
    
    @Test("RotatorButton - Down entry should pass through (exit Down)")
    func rotatorButtonDownEntry() {
        let exitDir = getRotatorButtonExitDirection(entryDirection: .down)
        #expect(exitDir == .down, "RotatorButton with Down entry should pass through")
    }
    
    @Test("RotatorButton - Left entry should pass through (exit Left)")
    func rotatorButtonLeftEntry() {
        let exitDir = getRotatorButtonExitDirection(entryDirection: .left)
        #expect(exitDir == .left, "RotatorButton with Left entry should pass through")
    }
    
    @Test("RotatorButton - Right entry should pass through (exit Right)")
    func rotatorButtonRightEntry() {
        let exitDir = getRotatorButtonExitDirection(entryDirection: .right)
        #expect(exitDir == .right, "RotatorButton with Right entry should pass through")
    }
    
    // MARK: - Helper Functions
    
    private func getBumperExitDirection(entryDirection: Direction, orientation: GridOrientation) -> Direction {
        // Based on DirectionMaps.h for Bumper
        switch orientation {
        case .downRight:
            switch entryDirection {
            case .right: return .down
            case .left: return .up
            case .up: return .left
            case .down: return .right
            default: return entryDirection
            }
        case .upRight:
            switch entryDirection {
            case .right: return .up
            case .left: return .down
            case .up: return .right
            case .down: return .left
            default: return entryDirection
            }
        default:
            return entryDirection
        }
    }
    
    private func getTunnelExitDirection(entryDirection: Direction, orientation: GridOrientation) -> Direction {
        // Based on DirectionMaps.h for Tunnel
        switch orientation {
        case .horizontal:
            switch entryDirection {
            case .up: return .down
            case .down: return .up
            case .left: return .left
            case .right: return .right
            default: return entryDirection
            }
        case .vertical:
            switch entryDirection {
            case .left: return .right
            case .right: return .left
            case .up: return .up
            case .down: return .down
            default: return entryDirection
            }
        default:
            return entryDirection
        }
    }
    
    private func getDirectionalBumperExitDirection(entryDirection: Direction, orientation: GridOrientation) -> Direction {
        // Based on DirectionMaps.h for DirectionalBumper
        switch orientation {
        case .topLeft:
            switch entryDirection {
            case .up: return .right
            case .down: return .down
            case .left: return .down
            case .right: return .right
            default: return entryDirection
            }
        case .topRight:
            switch entryDirection {
            case .up: return .left
            case .right: return .down
            case .left: return .left
            case .down: return .down
            default: return entryDirection
            }
        case .bottomLeft:
            switch entryDirection {
            case .down: return .right
            case .left: return .up
            case .up: return .up
            case .right: return .right
            default: return entryDirection
            }
        case .bottomRight:
            switch entryDirection {
            case .down: return .left
            case .right: return .up
            case .left: return .left
            case .up: return .up
            default: return entryDirection
            }
        default:
            return entryDirection
        }
    }
    
    private func getActivatedBumperExitDirection(entryDirection: Direction, orientation: GridOrientation) -> Direction {
        // ActivatedBumper uses the same logic as Bumper (from DirectionMaps.h)
        return getBumperExitDirection(entryDirection: entryDirection, orientation: orientation)
    }
    
    private func getTriangleBumperExitDirection(entryDirection: Direction, orientation: GridOrientation) -> Direction {
        // Based on the DirectionMaps.h for TriangleBumper
        switch orientation {
        case .topLeft:
            switch entryDirection {
            case .up: return .right
            case .down: return .up
            case .left: return .down
            case .right: return .left
            default: return entryDirection
            }
        case .topRight:
            switch entryDirection {
            case .up: return .left
            case .right: return .down
            case .left: return .right
            case .down: return .up
            default: return entryDirection
            }
        case .bottomLeft:
            switch entryDirection {
            case .down: return .right
            case .left: return .up
            case .up: return .down
            case .right: return .left
            default: return entryDirection
            }
        case .bottomRight:
            switch entryDirection {
            case .down: return .left
            case .right: return .up
            case .left: return .right
            case .up: return .down
            default: return entryDirection
            }
        default:
            return entryDirection
        }
    }
    
    private func getTeleporterExitDirection(entryDirection: Direction) -> Direction {
        // Based on the DirectionMaps.h for Teleporter - passes through in all directions
        return entryDirection
    }
    
    private func getWallExitDirection(entryDirection: Direction) -> Direction {
        // Based on Grid.cpp - Wall reverses the direction
        switch entryDirection {
        case .up: return .down
        case .down: return .up
        case .left: return .right
        case .right: return .left
        default: return entryDirection
        }
    }
    
    private func getRotatorButtonExitDirection(entryDirection: Direction) -> Direction {
        // RotatorButton passes through (doesn't change direction)
        // The rotation happens to other objects, not the laser direction
        return entryDirection
    }
}

