#include <iostream>
#include <vector>
#include <set>
#include <cstdlib>
#include <ctime>
#include <sstream>
#include <unordered_map>
#include <random>
#include <list>
#include "Grid.h"
#include "GridCell.h"
#include "DirectionMaps.h"

// Constructor implementation
Grid::Grid(int size, int minObjects, int maxObjects, std::vector<GridCellType> objectTypes)
    : gridSize(size)
    , minObjects(minObjects)
    , maxObjects(maxObjects)
    , objectTypes(objectTypes)
    , rng(std::random_device{}()) {
    std::cout << "Grid constructor - Start" << std::endl;
    std::cout.flush();
        
    // Initialize pos list
    orderedPosList = std::vector<std::pair<Pos, Pos>>();
    
    try {
        gridCells.resize(gridSize, std::vector<GridCell>(gridSize));
        std::cout << "Grid constructor - Resized grid to " << size << "x" << size << std::endl;
    } catch (const std::exception& e) {
        std::cout << "Grid constructor - Exception: " << e.what() << std::endl;
    } catch (...) {
        std::cout << "Grid constructor - Unknown exception" << std::endl;
    }
    std::cout.flush();
}

// Helper to get random number in range
int Grid::getRandomInt(int min, int max) const{
    std::uniform_int_distribution<int> dist(min, max);
    return dist(rng);
}

std::string Grid::DirectionToString(Direction dir) const {
    switch (dir) {
        case Direction::Up:    return "Up";
        case Direction::Down:  return "Down";
        case Direction::Left:  return "Left";
        case Direction::Right: return "Right";
        default:              return "Unknown";
    }
}

// Get the starting direction based on entry position
Direction Grid::getStartingDirection(const Pos& entryPos) const{
    if (entryPos.first == 0) return Direction::Down;   // Top edge
    if (entryPos.first == gridSize - 1) return Direction::Up; // Bottom edge
    if (entryPos.second == 0) return Direction::Right; // Left edge
    return Direction::Left;                            // Right edge
}

// Check if a position is within the center region of the grid
bool Grid::isWithinCenter(const Pos& pos) const {
    return (pos.first > 0 && pos.first < gridSize - 1) && (pos.second > 0 && pos.second < gridSize - 1);
}

// Check if a position is within the grid bounds
bool Grid::isWithinBounds(const Pos& pos) const {
    return (pos.first >= 0 && pos.first <= gridSize - 1) && (pos.second >= 0 && pos.second <= gridSize - 1);
}

// Find open positions in direction of laser
std::vector<Pos> Grid::findOpenPositions(const Pos& currentPos, Direction currentDirection) {
    std::vector<Pos> openPositionsInDirection;
    Pos nextPos = getNextPosition(currentPos, currentDirection);
    
    // Stop if first position is invalid
    if (nextPos == currentPos) {
        return openPositionsInDirection;
    }

    while (isWithinCenter(nextPos)) {
        if (openPositions.find(nextPos) != openPositions.end()) {
            if (gridCells[nextPos.first][nextPos.second].type == GridCellType::Empty) {
                openPositionsInDirection.push_back(nextPos);
            }
        }
        
        Pos prevPos = nextPos;
        nextPos = getNextPosition(nextPos, currentDirection);
        
        // Break if we're not moving anymore
        if (prevPos == nextPos) break;
    }
    
    return openPositionsInDirection;
}

// Calculate the next position based on the current direction
Pos Grid::getNextPosition(const Pos& currentPos, Direction direction) const {
    Pos nextPos = currentPos;
    switch (direction) {
        case Direction::Up:    nextPos = {currentPos.first - 1, currentPos.second}; break;    // Move up (decrease row)
        case Direction::Down:  nextPos = {currentPos.first + 1, currentPos.second}; break;    // Move down (increase row)
        case Direction::Left:  nextPos = {currentPos.first, currentPos.second - 1}; break;    // Move left (decrease column)
        case Direction::Right: nextPos = {currentPos.first, currentPos.second + 1}; break;    // Move right (increase column)
        default:              return currentPos;
    }
    
    if (!isWithinBounds(nextPos)) {
        return currentPos;
    }
    return nextPos;
}

// Get a random entry position on the edge of the grid, excluding the corners
Pos Grid::getEntryPosition() {
    int side = getRandomInt(0, 3);
    int pos = getRandomInt(1, gridSize - 2);

    switch (side) {
        case 0: return {0, pos};               // Top edge
        case 1: return {gridSize - 1, pos};    // Bottom edge
        case 2: return {pos, 0};              // Left edge
        default: return {pos, gridSize - 1};  // Right edge
    }
}

// Initialize the grid
void Grid::initializeGrid() {
    std::cout << "initializeGrid - Start" << std::endl;
    std::cout.flush();
    
    try {
        gridCells.clear();
        gridCells.resize(gridSize, std::vector<GridCell>(gridSize));
        usedIndices.clear(); // clear teleporter indicies list
        orderedPosList.clear(); // clear ordered positions list
        splitPathList.clear(); // clear split paths list
        std::cout << "initializeGrid - Grid reset complete" << std::endl;
    } catch (const std::exception& e) {
        std::cout << "initializeGrid - Exception: " << e.what() << std::endl;
    } catch (...) {
        std::cout << "initializeGrid - Unknown exception" << std::endl;
    }
    std::cout.flush();
}

// Select random orientation dependent on the grid cell type
Orientation Grid::getViableOrientation(GridCellType type) {
    std::vector<Orientation> viableOrientations;
    switch (type) {
        case GridCellType::Tunnel: 
            viableOrientations = {Orientation::Horizontal, Orientation::Vertical};
            break;
        case GridCellType::DirectionalBumper: 
            viableOrientations = {Orientation::TopLeft, Orientation::TopRight, Orientation::BottomLeft, Orientation::BottomRight};
            break;
        case GridCellType::Bumper: 
            viableOrientations = {Orientation::UpRight, Orientation::DownRight};
            break;
        case GridCellType::ActivatedBumper: 
            viableOrientations = {Orientation::UpRight, Orientation::DownRight};
            break;
        default:
            viableOrientations = {Orientation::None};
    }
    return viableOrientations[getRandomInt(0, int(viableOrientations.size()) - 1)];
}

Direction Grid::getNewDirection(GridCellType type, Direction currentDirection, 
                              Orientation orientation, const Pos& pos, int rotatorCount) {

    if (type == GridCellType::Wall) {
        // Reverse the direction based on current direction
        switch (currentDirection) {
            case Direction::Up:
                return Direction::Down;
            case Direction::Down:
                return Direction::Up;
            case Direction::Left:
                return Direction::Right;
            case Direction::Right:
                return Direction::Left;
            default:
                return currentDirection;
        }
    }

    if (type == GridCellType::RotatorButton) {
        std::cout << "\n=== Rotator Button Activated ===" << std::endl;
        std::cout << "Current rotator count: " << rotatorCount << std::endl;
        
        // Rotate all previously placed rotatable objects in the grid
        for (int i = 0; i < gridSize; i++) {
            for (int j = 0; j < gridSize; j++) {
                GridCell& cell = gridCells[i][j];
                // Only rotate objects that can be rotated and were placed before this rotator
                if ((cell.type == GridCellType::Tunnel ||
                     cell.type == GridCellType::Bumper ||
                     cell.type == GridCellType::ActivatedBumper ||
                     cell.type == GridCellType::DirectionalBumper ||
                     cell.type == GridCellType::TriangleBumper ||
                     cell.type == GridCellType::Splitter) &&
                    cell.rotationFactor < rotatorCount) {  // Only rotate objects placed before this rotator
                    
                    Orientation oldOrientation = cell.orientation;
                    // Rotate 90 degrees clockwise
                    switch (cell.orientation) {
                        case Orientation::Horizontal:
                            cell.orientation = Orientation::Vertical;
                            break;
                        case Orientation::Vertical:
                            cell.orientation = Orientation::Horizontal;
                            break;
                        case Orientation::UpRight:
                            cell.orientation = Orientation::DownRight;
                            break;
                        case Orientation::DownRight:
                            cell.orientation = Orientation::UpRight;
                            break;
                        case Orientation::TopRight:
                            cell.orientation = Orientation::BottomRight;
                            break;
                        case Orientation::BottomRight:
                            cell.orientation = Orientation::BottomLeft;
                            break;
                        case Orientation::BottomLeft:
                            cell.orientation = Orientation::TopLeft;
                            break;
                        case Orientation::TopLeft:
                            cell.orientation = Orientation::TopRight;
                            break;
                        case Orientation::SplitterUp:
                            cell.orientation = Orientation::SplitterRight;
                            break;
                        case Orientation::SplitterRight:
                            cell.orientation = Orientation::SplitterDown;
                            break;
                        case Orientation::SplitterDown:
                            cell.orientation = Orientation::SplitterLeft;
                            break;
                        case Orientation::SplitterLeft:
                            cell.orientation = Orientation::SplitterUp;
                            break;
                        default:
                            break;
                    }
                    cell.rotationFactor = rotatorCount;  // Update rotation factor
                    std::cout << "Rotated " << GridCellTypeToString(cell.type) << " at (" << i << "," << j 
                              << ") from " << int(oldOrientation) << " to " << int(cell.orientation) 
                              << " (rotation factor: " << cell.rotationFactor << ")" << std::endl;
                }
            }
        }
        std::cout << "=== End Rotator Button Activation ===\n" << std::endl;
        return currentDirection;
    }
    
    if (type == GridCellType::ActivatedBumper) {
        if (!gridCells[pos.first][pos.second].hasBeenActivated) {
            gridCells[pos.first][pos.second].hasBeenActivated = true;
            return currentDirection;
        }
        
        const auto& bumperMap = DirectionMaps::directionMaps.at(GridCellType::Bumper);
        auto orientIt = bumperMap.find(orientation);
        if (orientIt != bumperMap.end()) {
            auto dirIt = orientIt->second.find(currentDirection);
            if (dirIt != orientIt->second.end()) {
                return dirIt->second;
            }
        }
        return currentDirection;
    }
    
    // Handle other object types normally
    auto typeIt = DirectionMaps::directionMaps.find(type);
    if (typeIt != DirectionMaps::directionMaps.end()) {
        auto orientIt = typeIt->second.find(orientation);
        if (orientIt != typeIt->second.end()) {
            auto dirIt = orientIt->second.find(currentDirection);
            if (dirIt != orientIt->second.end()) {
                return dirIt->second;
            }
        }
    }
    return currentDirection;
}

// Helper function to rotate an orientation counterclockwise
Orientation rotateCounterClockwise(Orientation orientation) {
    Orientation newOrientation = orientation;
    switch (orientation) {
        case Orientation::TopRight: 
            newOrientation = Orientation::TopLeft;
            break;
        case Orientation::TopLeft: 
            newOrientation = Orientation::BottomLeft;
            break;
        case Orientation::BottomLeft: 
            newOrientation = Orientation::BottomRight;
            break;
        case Orientation::BottomRight: 
            newOrientation = Orientation::TopRight;
            break;
        case Orientation::Horizontal: 
            newOrientation = Orientation::Vertical;
            break;
        case Orientation::Vertical: 
            newOrientation = Orientation::Horizontal;
            break;
        case Orientation::UpRight:
            newOrientation = Orientation::DownRight;
            break;
        case Orientation::DownRight:
            newOrientation = Orientation::UpRight;
            break;
        case Orientation::SplitterUp: 
            newOrientation = Orientation::SplitterLeft;
            break;
        case Orientation::SplitterLeft: 
            newOrientation = Orientation::SplitterDown;
            break;
        case Orientation::SplitterDown: 
            newOrientation = Orientation::SplitterRight;
            break;
        case Orientation::SplitterRight: 
            newOrientation = Orientation::SplitterUp;
            break;
        default:
            break;
    }
    return newOrientation;
}

void Grid::initializeOpenPositions() {
    openPositions.clear();
    occupiedPositions.clear();
    
    // Add all valid positions within center of grid to openPositions
    for (int i = 1; i < gridSize - 1; i++) {
        for (int j = 1; j < gridSize - 1; j++) {
            openPositions.insert({i, j});
        }
    }
}

void Grid::removePosition(const Pos& pos) {
    std::cout << "Removing position (" << pos.first << "," << pos.second << ")" << std::endl;
    openPositions.erase(pos);
    occupiedPositions.insert(pos);
}

void Grid::reset() {
    // Clear all grid cells
    initializeGrid();
    
    // Reset positions
    entryPos = {0, 0};
    
    // Clear open/occupied positions
    openPositions.clear();
    occupiedPositions.clear();
    
    // Reset all cells to empty
    for (int i = 0; i < gridSize; i++) {
        for (int j = 0; j < gridSize; j++) {
            gridCells[i][j].type = GridCellType::Empty;
            gridCells[i][j].direction = Direction::None;
            gridCells[i][j].orientation = Orientation::None;
        }
    }
}

bool Grid::isPotentialNewObjectValid(Pos nextPos, Pos potentialPos, Direction currentDirection) const{
    // Check if any of the coordinates between nextPos and potentialPos are occupied
    if (currentDirection == Direction::Up) {
        for (int i = nextPos.first - 1; i >= potentialPos.first; i--) {
            if (gridCells[i][nextPos.second].type != GridCellType::Empty 
                && gridCells[i][nextPos.second].type != GridCellType::InBallPath) {
                return false;
            }
        }
    }
    else if (currentDirection == Direction::Down) {
        for (int i = nextPos.first + 1; i <= potentialPos.first; i++) {
            if (gridCells[i][nextPos.second].type != GridCellType::Empty 
                && gridCells[i][nextPos.second].type != GridCellType::InBallPath) {
                return false;
            }
        }
    }
    else if (currentDirection == Direction::Left) {
        for (int i = nextPos.second - 1; i >= potentialPos.second; i--) {
            if (gridCells[nextPos.first][i].type != GridCellType::Empty 
                && gridCells[nextPos.first][i].type != GridCellType::InBallPath) {
                return false;
            }
        }
    }
    else if (currentDirection == Direction::Right) {
        for (int i = nextPos.second + 1; i <= potentialPos.second; i++) {
            if (gridCells[nextPos.first][i].type != GridCellType::Empty 
                && gridCells[nextPos.first][i].type != GridCellType::InBallPath) {
                return false;
            }
        }
    }
    return true;
}

void Grid::addPositionToOrderedPosList(Pos position, Pos secondaryPosition) {
    orderedPosList.push_back({position, secondaryPosition});
}

std::vector<std::pair<Pos, Pos>> Grid::getOrderedPosList() {
    return orderedPosList;
}

int Grid::getNextAvailableTeleporterIndex() {
    // Generate random index until we find an unused one
    int index;
    do {
        index = getRandomInt(0, MAX_INDICES - 1);
    } while (usedIndices.find(index) != usedIndices.end());
    
    usedIndices.insert(index);
    return index;
}

void Grid::addDummyObjects(std::vector<GridCellType> objectTypes, int numDummyObjects) {

    // Select object types
    std::vector<GridCellType> dummyObjectsVec;
    for (int i = 0; i < numDummyObjects; ++i) {
        int randomPos = getRandomInt(0, objectTypes.size() - 1);
        dummyObjectsVec.push_back(objectTypes.at(randomPos));
    }
    
    std::vector<Pos> randomPositions;
    std::vector<Pos> temp_vec(openPositions.begin(), openPositions.end());

    std::random_device rd;
    std::mt19937 gen(rd());
    std::sample(temp_vec.begin(), temp_vec.end(), std::back_inserter(randomPositions),
                numDummyObjects, gen);
    
    // add dummy objects
    for (int i = 0; i < numDummyObjects; ++i) {
        Pos selectedPos = randomPositions[i];
        
        // Safety check: ensure we don't place dummy objects in InBallPath positions
        if (gridCells[selectedPos.first][selectedPos.second].type == GridCellType::InBallPath) {
            std::cout << "ERROR: Attempting to place dummy object in InBallPath position (" 
                      << selectedPos.first << "," << selectedPos.second << ") - regenerating grid" << std::endl;
            generateGrid(objectTypes, 0);
            return;
        }
        
        GridCellType selectedType = dummyObjectsVec[i];
        while (selectedType == GridCellType::Teleporter || selectedType == GridCellType::Splitter) {
            selectedType = objectTypes.at(getRandomInt(0, objectTypes.size() - 1));
        }
        Orientation randomOrientation = getViableOrientation(selectedType);
        gridCells[selectedPos.first][selectedPos.second].type = selectedType;
        gridCells[selectedPos.first][selectedPos.second].orientation = randomOrientation;
        gridCells[selectedPos.first][selectedPos.second].startingOrientation = randomOrientation;  // Store original orientation
        removePosition(randomPositions[i]);
        // std::cout << "* Placed dummy object " << GridCellTypeToString(selectedType) << " at (" << selectedPos.first << "," << selectedPos.second << ")" << std::endl;
    }
}

// Helper function to place initial object
void Grid::placeInitialObject(const Pos& currentPos, Direction currentDirection, 
                            const std::vector<GridCellType>& filteredTypes,
                            std::set<GridCellType>& usedObjectTypes,
                            std::vector<TeleporterPair>& teleporterPairs,
                            int& objectsPlaced,
                            int rotatorCount) {
    Pos _ = getNextPosition(currentPos, currentDirection);
    // Note: Position will be added by handlePath, so we don't add it here to avoid duplicates
    std::vector<Pos> initialOpenPositions = findOpenPositions(currentPos, currentDirection);
    
    if (!initialOpenPositions.empty()) {
        int randomIndex = getRandomInt(0, int(initialOpenPositions.size()) - 1);
        Pos selectedPos = initialOpenPositions[randomIndex];
        
        GridCellType randomType = filteredTypes[getRandomInt(0, int(filteredTypes.size()) - 1)];
        Orientation randomOrientation = getViableOrientation(randomType);
        
        // Set both orientation and startingOrientation to the same value initially
        gridCells[selectedPos.first][selectedPos.second].orientation = randomOrientation;
        gridCells[selectedPos.first][selectedPos.second].startingOrientation = randomOrientation;
        gridCells[selectedPos.first][selectedPos.second].rotationFactor = rotatorCount;
        
        if (usedObjectTypes.find(randomType) == usedObjectTypes.end() && int(randomType) != 0) {
            usedObjectTypes.insert(randomType);
        }
        
        if (randomType == GridCellType::Teleporter) {
            placeTeleporterPair(selectedPos, randomType, teleporterPairs, objectsPlaced);
        } else {
            placeRegularObject(selectedPos, randomType, randomOrientation, objectsPlaced, currentDirection);
        }
    }
}

// Helper function to place a regular object
void Grid::placeRegularObject(const Pos& pos, GridCellType type, Orientation orientation, int& objectsPlaced, Direction currentDirection) {
    gridCells[pos.first][pos.second].type = type;
    
    // For splitters, set orientation based on current direction
    if (type == GridCellType::Splitter) {
            // Set splitter orientation to match the incoming direction
        switch (currentDirection) {
                case Direction::Up:
                orientation = Orientation::SplitterDown;
                    break;
                case Direction::Down:
                orientation = Orientation::SplitterUp;
                    break;
                case Direction::Left:
                orientation = Orientation::SplitterRight;
                    break;
                case Direction::Right:
                orientation = Orientation::SplitterLeft;
                    break;
                default:
                    orientation = Orientation::SplitterUp;
                    break;
            }
    }
    
    // Get the current rotator count
    int rotatorCount = gridCells[pos.first][pos.second].rotationFactor;
    
    // Calculate and store the starting orientation
    // For objects placed after a rotator, we need to rotate counter-clockwise by (rotatorCount * 90) degrees
    Orientation startingOrientation = orientation;
    for (int r = 0; r < rotatorCount; r++) {
        startingOrientation = rotateCounterClockwise(startingOrientation);
    }
    
    // Store both orientations
    gridCells[pos.first][pos.second].orientation = orientation;
    gridCells[pos.first][pos.second].startingOrientation = startingOrientation;
    
    removePosition(pos);
    objectsPlaced++;
}

// Helper function to place a teleporter pair
void Grid::placeTeleporterPair(const Pos& selectedPos, GridCellType type,
                             std::vector<TeleporterPair>& teleporterPairs,
                             int& objectsPlaced) {
    int newIndex = getNextAvailableTeleporterIndex();
    
    // Place first teleporter
    gridCells[selectedPos.first][selectedPos.second].type = GridCellType::Teleporter;
    gridCells[selectedPos.first][selectedPos.second].teleporterIndex = newIndex;
    removePosition(selectedPos);
    
    // Find position for partner teleporter
    std::vector<Pos> remainingPositions(openPositions.begin(), openPositions.end());
    if (!remainingPositions.empty()) {
        int partnerIndex = getRandomInt(0, int(remainingPositions.size()) - 1);
        Pos partnerPos = remainingPositions[partnerIndex];
        
        // Place partner teleporter
        gridCells[partnerPos.first][partnerPos.second].type = GridCellType::Teleporter;
        gridCells[partnerPos.first][partnerPos.second].teleporterIndex = newIndex;
        removePosition(partnerPos);
        
        teleporterPairs.push_back({selectedPos, partnerPos, newIndex});
        objectsPlaced += 2;
    }
}

// Helper function to handle object placement during path traversal
bool Grid::tryPlaceObjectDuringPath(const Pos& nextPos, Direction nextDirection,
                                  const std::vector<GridCellType>& filteredTypes,
                                  std::set<GridCellType>& usedObjectTypes,
                                  std::vector<TeleporterPair>& teleporterPairs,
                                  int& objectsPlaced,
                                  int rotatorCount,
                                  bool& hasSplitter) {
    if (objectsPlaced < minObjects) {
        std::vector<Pos> openPositionsInDirection = findOpenPositions(nextPos, nextDirection);
        if (!openPositionsInDirection.empty()) {
            int randomIndex = getRandomInt(0, int(openPositionsInDirection.size()) - 1);
            Pos selectedPos = openPositionsInDirection[randomIndex];

            if (!isPotentialNewObjectValid(nextPos, selectedPos, nextDirection)) {
                return false;
            }

            // Filter out Splitter from available types if we're in a sub-path
            std::vector<GridCellType> availableTypes = filteredTypes;
            if (hasSplitter) {
                availableTypes.erase(
                    std::remove_if(availableTypes.begin(), availableTypes.end(),
                        [](GridCellType type) { return type == GridCellType::Splitter; }),
                    availableTypes.end()
                );
            }

            if (availableTypes.empty()) {
                return false;
            }

            GridCellType randomType = availableTypes[getRandomInt(0, int(availableTypes.size()) - 1)];
            Orientation randomOrientation = getViableOrientation(randomType);
            
            // Compute startingOrientation by rotating randomOrientation counterclockwise by rotatorCount times
            Orientation startingOrientation = randomOrientation;
            for (int r = 0; r < rotatorCount; ++r) {
                startingOrientation = rotateCounterClockwise(startingOrientation);
            }
            gridCells[selectedPos.first][selectedPos.second].startingOrientation = startingOrientation;
            gridCells[selectedPos.first][selectedPos.second].orientation = randomOrientation;
            gridCells[selectedPos.first][selectedPos.second].rotationFactor = rotatorCount;
            
            if (randomType == GridCellType::Teleporter) {
                placeTeleporterPair(selectedPos, randomType, teleporterPairs, objectsPlaced);
            } else {
                placeRegularObject(selectedPos, randomType, randomOrientation, objectsPlaced, nextDirection);
            }
            
            // Track that this object type has been used
            if (randomType != GridCellType::Empty) {
                usedObjectTypes.insert(randomType);
            }
            return true;
        }
    }
    return false;
}

// Helper function to count objects in the grid and return unique types
std::pair<int, std::set<GridCellType>> Grid::countObjectsInGrid() const {
    int count = 0;
    std::set<GridCellType> uniqueTypes;
    
    for (int i = 0; i < gridSize; i++) {
        for (int j = 0; j < gridSize; j++) {
            GridCellType type = gridCells[i][j].type;
            if (type != GridCellType::Empty && 
                type != GridCellType::InBallPath && 
                type != GridCellType::Entry && 
                type != GridCellType::Exit) {
                // Track unique types
                uniqueTypes.insert(type);
                // Count total objects in grid
                count++;
            }
        }
    }
    
    // Print unique types found
    
    return {count, uniqueTypes};
}

// Helper function to validate grid generation
bool Grid::validateGridGeneration(const Pos& entryPos, const Pos& exitPos,
                                const std::set<GridCellType>& usedObjectTypes,
                                const std::vector<GridCellType>& filteredTypes,
                                int objectsPlaced) {
    // Count actual objects in the grid and get unique types
    auto [actualObjectsPlaced, actualTypes] = countObjectsInGrid();
    
    // Check if all required types are present in the grid
    bool allTypesPresent = true;
    for (const auto& requiredType : filteredTypes) {
        if (actualTypes.find(requiredType) == actualTypes.end()) {
            std::cout << "Missing required type: " << int(requiredType) << std::endl;
            allTypesPresent = false;
        }
    }
    
    if (!allTypesPresent) {
        std::cout << "Grid is invalid, not all viable object types are used in path, regenerating" << std::endl;
        std::cout << "Types found in grid: ";
        for (const auto& type : actualTypes) {
            std::cout << int(type) << " ";
        }
        std::cout << std::endl;
        std::cout << "Required types: ";
        for (const auto& type : filteredTypes) {
            std::cout << int(type) << " ";
        }
        std::cout << std::endl;
        return false;
    }
    
    if (actualObjectsPlaced < minObjects) {
        std::cout << "Grid is invalid, not enough objects (found " << actualObjectsPlaced 
                  << ", minimum required: " << minObjects << "), regenerating" << std::endl;
        return false;
    }
    
    if (actualObjectsPlaced > maxObjects) {
        std::cout << "Grid is invalid, too many objects (found " << actualObjectsPlaced
                  << ", maximum is: " << maxObjects << "), regenerating" << std::endl;
        return false;
    }
    
    if (entryPos == exitPos) {
        std::cout << "Grid is invalid due to start and end positions being equal, regenerating" << std::endl;
        return false;
    }
    
    // Check for correct number of exits when splitter is present
    bool hasSplitter = false;
    int exitCount = 0;
    for (int i = 0; i < gridSize; ++i) {
        for (int j = 0; j < gridSize; ++j) {
            if (gridCells[i][j].type == GridCellType::Splitter) {
                hasSplitter = true;
            }
            if (gridCells[i][j].type == GridCellType::Exit) {
                exitCount++;
            }
        }
    }
    
    if (hasSplitter && exitCount != 2) {
        std::cout << "Grid is invalid, splitter present but found " << exitCount 
                  << " exits (expected 2), regenerating" << std::endl;
        return false;
    }
    
    return true;
}

// Helper function to handle a single path
void Grid::handlePath(Pos& currentPos, Direction& currentDirection,
                     const std::vector<GridCellType>& filteredTypes,
                     std::set<GridCellType>& usedObjectTypes,
                     std::vector<TeleporterPair>& teleporterPairs,
                     int& objectsPlaced,
                     int& rotatorCount,
                     bool& hasSplitter) {
    Pos nextPos = getNextPosition(currentPos, currentDirection);
    
    // Always add position, even if revisited
    addPositionToOrderedPosList(nextPos);  // Secondary position defaults to (-1, -1)
    
    if (!isWithinCenter(nextPos)) {
        gridCells[nextPos.first][nextPos.second].type = GridCellType::Exit;
        currentPos = nextPos;  // Update current position before returning
        return;
    }
    
    if (gridCells[nextPos.first][nextPos.second].type == GridCellType::Empty) {
        gridCells[nextPos.first][nextPos.second].type = GridCellType::InBallPath;
        removePosition(nextPos);
    }
    
    if (gridCells[nextPos.first][nextPos.second].type != GridCellType::Empty && 
        gridCells[nextPos.first][nextPos.second].type != GridCellType::InBallPath) {
        
        GridCellType cellType = gridCells[nextPos.first][nextPos.second].type;
        Orientation cellOrientation = gridCells[nextPos.first][nextPos.second].orientation;
        
        if (cellType == GridCellType::Teleporter) {
            for (const auto& pair : teleporterPairs) {
                if (nextPos == pair.first) {
                    nextPos = pair.second;
                    break;
                } else if (nextPos == pair.second) {
                    nextPos = pair.first;
                    break;
                }
            }
            // Always add teleporter destination, even if revisited
            addPositionToOrderedPosList(nextPos);
        }
        
        if (cellType == GridCellType::Splitter) {
            handleSplitter(nextPos.first, nextPos.second, currentDirection, rotatorCount, hasSplitter);
            currentPos = nextPos;  // Update current position before returning
            return;  // Important: Return after handling splitter to prevent continuing through it
        }
        
        if (cellType == GridCellType::RotatorButton) {
            rotatorCount++;  // Increment rotator count when encountering a rotator button
        }
        
        currentDirection = getNewDirection(cellType, currentDirection, cellOrientation, nextPos, rotatorCount);
        tryPlaceObjectDuringPath(nextPos, currentDirection, filteredTypes, usedObjectTypes, teleporterPairs, objectsPlaced, rotatorCount, hasSplitter);
    }
    
    currentPos = nextPos;
}

void Grid::initializeSplitterCell(int row, int col, Direction incomingDirection) {
    GridCell& cell = gridCells[row][col];
    std::cout << "Current splitter cell type: " << GridCellTypeToString(cell.type) << std::endl;
    std::cout << "Current splitter orientation: " << int(cell.orientation) << std::endl;
    
    // Set splitter orientation based on incoming direction
    switch (incomingDirection) {
        case Direction::Up:
            cell.orientation = Orientation::SplitterDown;
            std::cout << "Setting splitter orientation to SplitterDown (incoming Up)" << std::endl;
            break;
        case Direction::Down:
            cell.orientation = Orientation::SplitterUp;
            std::cout << "Setting splitter orientation to SplitterUp (incoming Down)" << std::endl;
            break;
        case Direction::Left:
            cell.orientation = Orientation::SplitterRight;
            std::cout << "Setting splitter orientation to SplitterRight (incoming Left)" << std::endl;
            break;
        case Direction::Right:
            cell.orientation = Orientation::SplitterLeft;
            std::cout << "Setting splitter orientation to SplitterLeft (incoming Right)" << std::endl;
            break;
        default:
            std::cout << "ERROR: Invalid incoming direction for splitter!" << std::endl;
            return;
    }
}

std::pair<Direction, Direction> Grid::getSplitDirections(Direction incomingDirection) {
    Direction primaryDirection, secondaryDirection;
    switch (incomingDirection) {
        case Direction::Up:
        case Direction::Down:
            primaryDirection = Direction::Left;
            secondaryDirection = Direction::Right;
            std::cout << "Splitting horizontally (Left/Right)" << std::endl;
            break;
        case Direction::Left:
        case Direction::Right:
            primaryDirection = Direction::Up;
            secondaryDirection = Direction::Down;
            std::cout << "Splitting vertically (Up/Down)" << std::endl;
            break;
        default:
            std::cout << "ERROR: Invalid incoming direction for split directions!" << std::endl;
            return {Direction::None, Direction::None};
    }
    return {primaryDirection, secondaryDirection};
}

void Grid::processSplitPath(Pos& currentPos, Direction& currentDirection,
                         const std::vector<GridCellType>& filteredTypes,
                         std::set<GridCellType>& usedObjectTypes,
                         std::vector<TeleporterPair>& teleporterPairs,
                         int& objectsPlaced,
                         int& rotatorCount,
                         bool& hasSplitter,
                         bool isPrimaryPath,
                         int& pathObjectsPlaced,
                         std::set<Pos>& visitedPositions,
                         bool& primaryComplete,
                         bool& secondaryComplete,
                         bool& primaryTurn,
                         int minObjectsPerPath) {
    Pos nextPos = getNextPosition(currentPos, currentDirection);
    
    // Track positions separately for each path
    if (isPrimaryPath) {
        primarySplitPath.push_back(nextPos);
    } else {
        secondarySplitPath.push_back(nextPos);
    }
    
    // Note: We don't add to orderedPosList here to avoid duplication
    // Positions will be added after object interactions or path continuation
    
    if (!isWithinCenter(nextPos)) {
        std::cout << (isPrimaryPath ? "Primary" : "Secondary") << " path reached edge at (" 
                  << nextPos.first << "," << nextPos.second << ")" << std::endl;
        handleSplitterPathCompletion(currentPos, isPrimaryPath ? primaryComplete : secondaryComplete,
                                   pathObjectsPlaced, minObjectsPerPath, currentDirection, visitedPositions);
        return;
    }
    
    if (visitedPositions.find(nextPos) != visitedPositions.end()) {
        std::cout << "ERROR: Loop detected at (" << nextPos.first << "," << nextPos.second 
                  << ") - regenerating grid" << std::endl;
        generateGrid(objectTypes, 0);
        return;
    }
    
    visitedPositions.insert(nextPos);
    
    GridCellType cellType = gridCells[nextPos.first][nextPos.second].type;
    Orientation cellOrientation = gridCells[nextPos.first][nextPos.second].orientation;
    
    if ((isPrimaryPath == primaryTurn) && !(isPrimaryPath ? primaryComplete : secondaryComplete) && 
        openPositions.find(nextPos) != openPositions.end()) {
        
        // Filter out Splitter from available types if we're in a sub-path
        std::vector<GridCellType> availableTypes = filteredTypes;
        if (hasSplitter) {
            availableTypes.erase(
                std::remove_if(availableTypes.begin(), availableTypes.end(),
                    [](GridCellType type) { return type == GridCellType::Splitter; }),
                availableTypes.end()
            );
        }

        if (availableTypes.empty()) {
            std::cout << "No available object types after filtering out splitter" << std::endl;
            std::cout << "=== End " << (isPrimaryPath ? "Primary" : "Secondary") << " Path Step ===\n" << std::endl;
            return;
        }

        GridCellType randomType = availableTypes[getRandomInt(0, int(availableTypes.size()) - 1)];
        Orientation randomOrientation = getViableOrientation(randomType);
        
        // Set the placement order for this object
        gridCells[nextPos.first][nextPos.second].placementOrder = objectsPlaced;
        
        // Count how many rotator buttons were placed before this object
        int rotatorsBeforeThis = 0;
        for (int i = 0; i < gridSize; i++) {
            for (int j = 0; j < gridSize; j++) {
                if (gridCells[i][j].type == GridCellType::RotatorButton && 
                    gridCells[i][j].placementOrder < objectsPlaced) {
                    rotatorsBeforeThis++;
                }
            }
        }
        
        // Compute startingOrientation by rotating randomOrientation counterclockwise by rotatorsBeforeThis times
        Orientation startingOrientation = randomOrientation;
        for (int r = 0; r < rotatorsBeforeThis; ++r) {
            startingOrientation = rotateCounterClockwise(startingOrientation);
        }
        
        gridCells[nextPos.first][nextPos.second].startingOrientation = startingOrientation;
        gridCells[nextPos.first][nextPos.second].orientation = randomOrientation;
        gridCells[nextPos.first][nextPos.second].rotationFactor = rotatorsBeforeThis;
        
        if (randomType == GridCellType::Teleporter) {
            placeTeleporterPair(nextPos, randomType, teleporterPairs, objectsPlaced);
        } else {
            placeRegularObject(nextPos, randomType, randomOrientation, objectsPlaced, currentDirection);
        }
        
        pathObjectsPlaced++;
        primaryTurn = !primaryTurn;  // Switch turns after placing an object
        
        // After placing an object, process the interaction with it
        GridCellType placedCellType = gridCells[nextPos.first][nextPos.second].type;
        Orientation placedCellOrientation = gridCells[nextPos.first][nextPos.second].orientation;
        
        if (placedCellType == GridCellType::Teleporter) {
            for (const auto& pair : teleporterPairs) {
                if (nextPos == pair.first) {
                    nextPos = pair.second;
                    addPositionToOrderedPosList(nextPos);
                    break;
                } else if (nextPos == pair.second) {
                    nextPos = pair.first;
                    addPositionToOrderedPosList(nextPos);
                    break;
                }
            }
        }
        
        if (placedCellType == GridCellType::Splitter) {
            std::cout << "ERROR: Encountered second splitter at (" << nextPos.first << "," << nextPos.second 
                      << ") - regenerating grid" << std::endl;
            generateGrid(objectTypes, 0);
            return;
        }
        
        if (placedCellType == GridCellType::RotatorButton) {
            rotatorCount++;
        }
        
        // Update direction based on object interaction
        Direction newDirection = getNewDirection(placedCellType, currentDirection, placedCellOrientation, nextPos, rotatorCount);
        currentDirection = newDirection;
        
        // After processing object interaction, continue moving in the new direction
        Pos nextPosAfterInteraction = getNextPosition(nextPos, currentDirection);
        nextPos = nextPosAfterInteraction;
        
        // Add position to ordered list with independent path progression
        if (isPrimaryPath) {
            // For primary path, add a new entry with current secondary position (if any)
            Pos currentSecondaryPos = Pos(-1, -1);
            if (!orderedPosList.empty() && orderedPosList.back().second != Pos(-1, -1)) {
                currentSecondaryPos = orderedPosList.back().second;
            }
            addPositionToOrderedPosList(nextPos, currentSecondaryPos);
        } else {
            // For secondary path, update the last entry's secondary position
            if (!orderedPosList.empty()) {
                orderedPosList.back().second = nextPos;
            } else {
                // If no primary path entry exists yet, create one with (-1, -1) for primary
                addPositionToOrderedPosList(Pos(-1, -1), nextPos);
            }
        }
    } else if (cellType != GridCellType::Empty && cellType != GridCellType::InBallPath) {
        std::cout << "Processing interaction with existing " << GridCellTypeToString(cellType) << "..." << std::endl;
        
        if (cellType == GridCellType::Teleporter) {
            for (const auto& pair : teleporterPairs) {
                if (nextPos == pair.first) {
                    nextPos = pair.second;
                    std::cout << "Teleporting to: (" << nextPos.first << "," << nextPos.second << ")" << std::endl;
                    addPositionToOrderedPosList(nextPos);
                    break;
                } else if (nextPos == pair.second) {
                    nextPos = pair.first;
                    std::cout << "Teleporting to: (" << nextPos.first << "," << nextPos.second << ")" << std::endl;
                    addPositionToOrderedPosList(nextPos);
                    break;
                }
            }
        }
        
        if (cellType == GridCellType::Splitter) {
            std::cout << "ERROR: Encountered second splitter at (" << nextPos.first << "," << nextPos.second 
                      << ") - regenerating grid" << std::endl;
            generateGrid(objectTypes, 0);
            return;
        }
        
        if (cellType == GridCellType::RotatorButton) {
            rotatorCount++;
            std::cout << "Rotator button activated, new count: " << rotatorCount << std::endl;
        }
        
        // Update direction based on object interaction
        Direction newDirection = getNewDirection(cellType, currentDirection, cellOrientation, nextPos, rotatorCount);
        std::cout << "Direction changed from " << DirectionToString(currentDirection) 
                  << " to " << DirectionToString(newDirection) << std::endl;
        currentDirection = newDirection;
        
        // After processing object interaction, continue moving in the new direction
        // This ensures the laser continues along its path after interacting with objects
        Pos nextPosAfterInteraction = getNextPosition(nextPos, currentDirection);
        std::cout << "Moving to next position after interaction: (" << nextPosAfterInteraction.first << "," << nextPosAfterInteraction.second << ")" << std::endl;
        nextPos = nextPosAfterInteraction;
        
        // Add position to ordered list with independent path progression
        if (isPrimaryPath) {
            // For primary path, add a new entry with current secondary position (if any)
            Pos currentSecondaryPos = Pos(-1, -1);
            if (!orderedPosList.empty() && orderedPosList.back().second != Pos(-1, -1)) {
                currentSecondaryPos = orderedPosList.back().second;
            }
            addPositionToOrderedPosList(nextPos, currentSecondaryPos);
        } else {
            // For secondary path, update the last entry's secondary position
            if (!orderedPosList.empty()) {
                orderedPosList.back().second = nextPos;
            } else {
                // If no primary path entry exists yet, create one with (-1, -1) for primary
                addPositionToOrderedPosList(Pos(-1, -1), nextPos);
            }
        }
    }
    
    // If we didn't place an object or interact with an existing object, 
    // we still need to add the position to the ordered list
    if (cellType == GridCellType::Empty || cellType == GridCellType::InBallPath) {
        // Add position to ordered list with independent path progression
        if (isPrimaryPath) {
            // For primary path, add a new entry with current secondary position (if any)
            Pos currentSecondaryPos = Pos(-1, -1);
            if (!orderedPosList.empty() && orderedPosList.back().second != Pos(-1, -1)) {
                currentSecondaryPos = orderedPosList.back().second;
            }
            addPositionToOrderedPosList(nextPos, currentSecondaryPos);
        } else {
            // For secondary path, update the last entry's secondary position
            if (!orderedPosList.empty()) {
                orderedPosList.back().second = nextPos;
            } else {
                // If no primary path entry exists yet, create one with (-1, -1) for primary
                addPositionToOrderedPosList(Pos(-1, -1), nextPos);
            }
        }
    }
    
    // Mark the current position as InBallPath if it's empty (this is the position the laser is actually occupying)
    if (gridCells[nextPos.first][nextPos.second].type == GridCellType::Empty) {
        gridCells[nextPos.first][nextPos.second].type = GridCellType::InBallPath;
        removePosition(nextPos);
    }
    
    currentPos = nextPos;
}

void Grid::handleSplitterPathCompletion(Pos& currentPos, bool& pathComplete, 
                                      int pathObjectsPlaced, int minObjectsPerPath,
                                      Direction& currentDirection,
                                      std::set<Pos>& visitedPositions) {
    if (pathObjectsPlaced >= minObjectsPerPath) {
        // Check if the current position is actually on the grid edge
        if (!isWithinCenter(currentPos)) {
            addPositionToOrderedPosList(currentPos);
            gridCells[currentPos.first][currentPos.second].type = GridCellType::Exit;
            std::cout << "Path reached exit at (" << currentPos.first << "," << currentPos.second << ")" << std::endl;
            pathComplete = true;
        } else {
            // Current position is not on the edge, try to find an edge position
            std::cout << "WARNING: Current position (" << currentPos.first << "," << currentPos.second 
                      << ") is not on grid edge, attempting to find edge position..." << std::endl;
            
            // Try to move in the current direction until we reach an edge
            Pos edgePos = currentPos;
            int attempts = 0;
            const int MAX_ATTEMPTS = gridSize; // Prevent infinite loops
            
            while (isWithinCenter(edgePos) && attempts < MAX_ATTEMPTS) {
                edgePos = getNextPosition(edgePos, currentDirection);
                attempts++;
            }
            
            if (!isWithinCenter(edgePos)) {
                addPositionToOrderedPosList(edgePos);
                gridCells[edgePos.first][edgePos.second].type = GridCellType::Exit;
                std::cout << "Found edge exit at (" << edgePos.first << "," << edgePos.second << ")" << std::endl;
                pathComplete = true;
            } else {
                // Could not find edge position, regenerate grid
                std::cout << "ERROR: Could not find valid edge position for exit - regenerating grid" << std::endl;
                generateGrid(objectTypes, 0);
                return;
            }
        }
    } else {
        // Try to find a different direction that keeps us in bounds and hasn't been visited
        std::cout << "ERROR: Invalid sub-path - regenerating grid" << std::endl;
        generateGrid(objectTypes, 0);
        return;
    }
}

void Grid::printSplitterDebugInfo(int iterationCount, int objectsPlaced, 
                                int primaryObjectsPlaced, int secondaryObjectsPlaced,
                                size_t splitStartIndex) {
    std::cout << "\n=== Splitter Handling Complete ===" << std::endl;
    std::cout << "Total iterations: " << iterationCount << std::endl;
    std::cout << "Total objects placed: " << objectsPlaced << std::endl;
    std::cout << "Primary objects placed: " << primaryObjectsPlaced << std::endl;
    std::cout << "Secondary objects placed: " << secondaryObjectsPlaced << std::endl;
    std::cout << "Final path length: " << orderedPosList.size() << std::endl;
    std::cout << "Positions added after split: " << (orderedPosList.size() - splitStartIndex) << std::endl;
    
    if (orderedPosList.size() > splitStartIndex) {
        std::cout << "Path positions after split:" << std::endl;
        for (size_t i = splitStartIndex; i < orderedPosList.size(); ++i) {
            const auto& pair = orderedPosList[i];
            std::cout << "  Position " << i << ": (" << pair.first.first << "," 
                      << pair.first.second << "), (" << pair.second.first << "," << pair.second.second << ")" << std::endl;
        }
    } else {
        std::cout << "WARNING: No positions were added to the path after splitter!" << std::endl;
    }
    
    std::cout << "\nFinal grid state:" << std::endl;
    std::cout << toASCII() << std::endl;
    std::cout << "=== End Splitter Handling ===\n" << std::endl;
}

void Grid::handleSplitter(int row, int col, Direction incomingDirection, int& rotatorCount, bool& hasSplitter) {
    
    // If we already have a splitter, regenerate the grid
    if (hasSplitter) {
        std::cout << "ERROR: Second splitter encountered - regenerating grid" << std::endl;
        generateGrid(objectTypes, 0);
        // TODO: Fetch attempts variable for the line above
        return;
    }
    
    // Mark that we now have a splitter
    hasSplitter = true;
    
    // Initialize splitter cell
    initializeSplitterCell(row, col, incomingDirection);
    
    // Get split directions
    auto [primaryDirection, secondaryDirection] = getSplitDirections(incomingDirection);
    if (primaryDirection == Direction::None || secondaryDirection == Direction::None) {
        std::cout << "ERROR: Invalid split directions - regenerating grid" << std::endl;
        generateGrid(objectTypes, 0);
        // TODO: Fetch attempts variable for the line above
        return;
    }
    
    // Store the current size of orderedPosList to track where the split begins
    size_t splitStartIndex = orderedPosList.size();
    
    // Create paths for both directions
    Pos primaryPos = {row, col};
    Pos secondaryPos = {row, col};
    Direction primaryCurrentDir = primaryDirection;
    Direction secondaryCurrentDir = secondaryDirection;
    
    // Initialize shared resources for both paths
    std::vector<GridCellType> filteredTypes;
    for (const auto& type : objectTypes) {
        if (type != GridCellType::Empty) {
            filteredTypes.push_back(type);
        }
    }

    
    std::set<GridCellType> usedObjectTypes;
    std::vector<TeleporterPair> teleporterPairs;
    int objectsPlaced = 0;
    
    // Initialize split path tracking vectors
    primarySplitPath.clear();
    secondarySplitPath.clear();
    
    // Add the splitter position to orderedPosList
    addPositionToOrderedPosList({row, col}, Pos(-1, -1));
    
    // Process both paths in an alternating fashion
    bool primaryComplete = false;
    bool secondaryComplete = false;
    bool primaryTurn = true; // Track whose turn it is to place an object
    int iterationCount = 0;
    int minObjectsPerPath = 1;
    int primaryObjectsPlaced = 0;
    int secondaryObjectsPlaced = 0;
    const int MAX_ITERATIONS = 100; // Maximum post-split iterations before regenerating
    std::set<Pos> visitedPositions; // Track visited positions to detect loops
    
    // Place initial objects for both paths
    processSplitPath(primaryPos, primaryCurrentDir, filteredTypes, usedObjectTypes,
                    teleporterPairs, objectsPlaced, rotatorCount, hasSplitter,
                    true, primaryObjectsPlaced, visitedPositions,
                    primaryComplete, secondaryComplete, primaryTurn, minObjectsPerPath);
    
    processSplitPath(secondaryPos, secondaryCurrentDir, filteredTypes, usedObjectTypes,
                    teleporterPairs, objectsPlaced, rotatorCount, hasSplitter,
                    false, secondaryObjectsPlaced, visitedPositions,
                    primaryComplete, secondaryComplete, primaryTurn, minObjectsPerPath);
    
    // Continue with alternating path processing
    while (!primaryComplete || !secondaryComplete) {
        iterationCount++;
        if (iterationCount > MAX_ITERATIONS) {
            std::cout << "ERROR: Exceeded maximum iterations (" << MAX_ITERATIONS << ") - regenerating grid" << std::endl;
            generateGrid(objectTypes, 0);
            // TODO: Fetch attempts variable for the line above
            return;
        }
        
        // Process paths in alternating fashion
        
        // Process paths in a more synchronized manner
        bool primaryMadeProgress = false;
        bool secondaryMadeProgress = false;
        
        // Always process both paths together to maintain synchronization
        // Handle primary path if not complete
        if (!primaryComplete) {
            processSplitPath(primaryPos, primaryCurrentDir, filteredTypes, usedObjectTypes,
                           teleporterPairs, objectsPlaced, rotatorCount, hasSplitter,
                           true, primaryObjectsPlaced, visitedPositions,
                           primaryComplete, secondaryComplete, primaryTurn, minObjectsPerPath);
            primaryMadeProgress = true;
        }
        
        // Handle secondary path if not complete
        if (!secondaryComplete) {
            processSplitPath(secondaryPos, secondaryCurrentDir, filteredTypes, usedObjectTypes,
                           teleporterPairs, objectsPlaced, rotatorCount, hasSplitter,
                           false, secondaryObjectsPlaced, visitedPositions,
                           primaryComplete, secondaryComplete, primaryTurn, minObjectsPerPath);
            secondaryMadeProgress = true;
        }
        
        // Debug grid state after each iteration
        std::cout << "\nGrid state after iteration " << iterationCount << ":" << std::endl;
        std::cout << toASCII() << std::endl;
    }
    
    // Print final debug information
    printSplitterDebugInfo(iterationCount, objectsPlaced, primaryObjectsPlaced,
                          secondaryObjectsPlaced, splitStartIndex);
    
    // Add sub-path summaries
    printSubPathSummaries(splitStartIndex);
    
    // Populate splitPathList with the split paths
    splitPathList.clear(); // Clear any existing split paths
    for (size_t i = splitStartIndex; i < orderedPosList.size(); ++i) {
        const auto& pair = orderedPosList[i];
        if (pair.first != Pos(-1, -1) || pair.second != Pos(-1, -1)) {
            splitPathList.push_back(pair);
            std::cout << "Added split path pair: (" << pair.first.first << "," << pair.first.second 
                      << "), (" << pair.second.first << "," << pair.second.second << ")" << std::endl;
        }
    }
    std::cout << "Total split paths added: " << splitPathList.size() << std::endl;
    
    // Validate exit positions
    if (!validateExitPositions()) {
        std::cout << "ERROR: Invalid exit positions detected - regenerating grid" << std::endl;
        generateGrid(objectTypes, 0);
        return;
    }
}

// Helper function to print sub-path summaries
void Grid::printSubPathSummaries(size_t splitStartIndex) {
    std::cout << "\n=== Sub-Path Summaries ===" << std::endl;
    
    // Find the splitter position
    Pos splitterPos;
    for (size_t i = 0; i < orderedPosList.size(); i++) {
        const auto& pair = orderedPosList[i];
        if (gridCells[pair.first.first][pair.first.second].type == GridCellType::Splitter) {
            splitterPos = pair.first;
            break;
        }
    }
    
    std::cout << "Splitter position: (" << splitterPos.first << "," << splitterPos.second << ")" << std::endl;
    std::cout << "Path positions after splitter (index " << splitStartIndex << "):" << std::endl;
    
    // Track which path each position belongs to
    std::vector<Pos> primaryPath;
    std::vector<Pos> secondaryPath;
    
    // First, add all positions before the splitter to both paths
    for (size_t i = 0; i < splitStartIndex; i++) {
        const auto& pair = orderedPosList[i];
        primaryPath.push_back(pair.first);
        secondaryPath.push_back(pair.first);  // Both paths share the same position before splitter
    }
    
    // Now add the positions after the splitter from the separate path vectors
    for (const auto& pos : primarySplitPath) {
        primaryPath.push_back(pos);
    }
    for (const auto& pos : secondarySplitPath) {
        secondaryPath.push_back(pos);
    }
    
    // Note: Primary and secondary paths can have different lengths - this is expected behavior
    
    // Print paths as paired tuples using the actual split paths
    std::cout << "\nPaired Path Positions:" << std::endl;
    size_t maxSteps = std::max(primarySplitPath.size(), secondarySplitPath.size());
    for (size_t i = 0; i < maxSteps; i++) {
        Pos primaryPos = (i < primarySplitPath.size()) ? primarySplitPath[i] : Pos(-1, -1);
        Pos secondaryPos = (i < secondarySplitPath.size()) ? secondarySplitPath[i] : Pos(-1, -1);
        std::cout << "({row: " << primaryPos.first << ", col: " << primaryPos.second << "}, "
                  << "{row: " << secondaryPos.first << ", col: " << secondaryPos.second << "})" << std::endl;
    }
    
    // Print step-by-step analysis
    std::cout << "\nStep-by-step analysis:" << std::endl;
    std::cout << "Primary split path (" << primarySplitPath.size() << " steps):" << std::endl;
    for (size_t i = 0; i < primarySplitPath.size(); i++) {
        const auto& pos = primarySplitPath[i];
        std::cout << "  Step " << i << ": (" << pos.first << "," << pos.second << ")" << std::endl;
    }
    
    std::cout << "Secondary split path (" << secondarySplitPath.size() << " steps):" << std::endl;
    for (size_t i = 0; i < secondarySplitPath.size(); i++) {
        const auto& pos = secondarySplitPath[i];
        std::cout << "  Step " << i << ": (" << pos.first << "," << pos.second << ")" << std::endl;
    }
    
    std::cout << "\nOrderedPosList entries after splitter:" << std::endl;
    for (size_t i = splitStartIndex; i < orderedPosList.size(); i++) {
        const auto& pair = orderedPosList[i];
        std::cout << "Entry " << i << ": ";
        if (pair.first != Pos(-1, -1)) {
            std::cout << "Primary: (" << pair.first.first << "," << pair.first.second << ") ";
        } else {
            std::cout << "Primary: (-1,-1) ";
        }
        if (pair.second != Pos(-1, -1)) {
            std::cout << "Secondary: (" << pair.second.first << "," << pair.second.second << ")";
        } else {
            std::cout << "Secondary: (-1,-1)";
        }
        std::cout << std::endl;
    }
    
    // Print detailed information about each path
    std::cout << "\nPrimary Path Details:" << std::endl;
    std::cout << "Start: (" << primaryPath.front().first << "," << primaryPath.front().second << ")" << std::endl;
    if (primaryPath.empty()) {
        std::cout << "WARNING: Primary path is empty!" << std::endl;
    } else {
        for (size_t i = 0; i < primaryPath.size(); i++) {
            const auto& pos = primaryPath[i];
            std::cout << i + 1 << ". (" << pos.first << "," << pos.second << ") - ";
            
            GridCellType type = gridCells[pos.first][pos.second].type;
            std::cout << GridCellTypeToString(type);
            
            // Only show orientation for objects that need it
            if (type == GridCellType::Tunnel ||
                type == GridCellType::Bumper ||
                type == GridCellType::ActivatedBumper ||
                type == GridCellType::DirectionalBumper ||
                type == GridCellType::TriangleBumper ||
                type == GridCellType::Splitter) {  // Teleporters don't need orientation
                int orientation = int(gridCells[pos.first][pos.second].orientation);
                std::cout << " (orientation: " << orientation << ")";
            }
            std::cout << std::endl;
        }
    }
    
    std::cout << "\nSecondary Path Details:" << std::endl;
    std::cout << "Start: (" << secondaryPath.front().first << "," << secondaryPath.front().second << ")" << std::endl;
    if (secondaryPath.empty()) {
        std::cout << "WARNING: Secondary path is empty!" << std::endl;
    } else {
        for (size_t i = 0; i < secondaryPath.size(); i++) {
            const auto& pos = secondaryPath[i];
            std::cout << i + 1 << ". (" << pos.first << "," << pos.second << ") - ";
            
            GridCellType type = gridCells[pos.first][pos.second].type;
            std::cout << GridCellTypeToString(type);
            
            // Only show orientation for objects that need it
            if (type == GridCellType::Tunnel ||
                type == GridCellType::Bumper ||
                type == GridCellType::ActivatedBumper ||
                type == GridCellType::DirectionalBumper ||
                type == GridCellType::TriangleBumper ||
                type == GridCellType::Splitter) {
                int orientation = int(gridCells[pos.first][pos.second].orientation);
                std::cout << " (orientation: " << orientation << ")";
            }
            std::cout << std::endl;
        }
    }
    
    // Print warnings if paths seem invalid
    if (primaryPath.empty() || secondaryPath.empty()) {
        std::cout << "\nWARNING: One or both paths are empty!" << std::endl;
    }
    
    std::cout << "=== End Sub-Path Summaries ===\n" << std::endl;
}

void Grid::generateGrid(std::vector<GridCellType> objectTypes, int attempt) {
    reset();
    std::cout << "\n=== Starting Grid Generation ===" << std::endl;
    
    // Filter out Empty type from object types
    std::vector<GridCellType> filteredTypes;
    for (const auto& type : objectTypes) {
        if (type != GridCellType::Empty) {
            filteredTypes.push_back(type);
        }
    }
    
    std::cout << "Object Types: ";
    for (int i = 0; i < filteredTypes.size(); ++i) {
        std::cout << GridCellTypeToString(filteredTypes[i]) << " ";
    }
    std::cout << std::endl;
    
    // Empty orderedPosList and reset usedObjectTypes
    orderedPosList.clear();
    std::set<GridCellType> usedObjectTypes;
    
    // Initial setup
    initializeGrid();
    initializeOpenPositions();
    
    // Place entry
    Pos entryPos = getEntryPosition();
    addPositionToOrderedPosList(entryPos);
    gridCells[entryPos.first][entryPos.second].type = GridCellType::Entry;
    
    // Initialize ball path
    Direction currentDirection = getStartingDirection(entryPos);
    Pos currentPos = entryPos;
    int objectsPlaced = 0;
    int rotatorCount = 0;
    bool hasSplitter = false;
    std::vector<TeleporterPair> teleporterPairs;
    
    // Place initial object
    placeInitialObject(currentPos, currentDirection, filteredTypes, usedObjectTypes, teleporterPairs, objectsPlaced, rotatorCount);
    
    int mainLoopCount = 0;
    Pos exitPos = Pos(0,0);
    
    while (true) {
        mainLoopCount++;
        if (mainLoopCount > 30) {
            generateGrid(objectTypes, attempt + 1);
            return;
        }
        
        handlePath(currentPos, currentDirection, filteredTypes, usedObjectTypes, teleporterPairs, objectsPlaced, rotatorCount, hasSplitter);
        
        // If we encountered a splitter, break out of the main loop since the splitter handler
        // will have already created the necessary paths and exits
        if (hasSplitter) {
            break;
        }
        
        if (!isWithinCenter(currentPos)) {
            exitPos = currentPos;
            break;
        }
    }

    // After path is complete and grid is valid, reset all orientations to their starting values
    for (int i = 0; i < gridSize; ++i) {
        for (int j = 0; j < gridSize; ++j) {
            GridCell& cell = gridCells[i][j];
            if (cell.type == GridCellType::Tunnel ||
                cell.type == GridCellType::Bumper ||
                cell.type == GridCellType::ActivatedBumper ||
                cell.type == GridCellType::DirectionalBumper ||
                cell.type == GridCellType::TriangleBumper) {
                // Reset to starting orientation
                cell.orientation = cell.startingOrientation;
            }
        }
    }

    // Add dummy objects
    int maxDummyObjects = floor(sqrt(openPositions.size()));
    int numDummyObjects = getRandomInt(0, maxDummyObjects);
    addDummyObjects(objectTypes, numDummyObjects);

    // Validate the grid using actual object count
    if (!validateGridGeneration(entryPos, exitPos, usedObjectTypes, filteredTypes, objectsPlaced)) {
        generateGrid(objectTypes, attempt + 1);
        return;
    }


}

// Convert the grid to an ASCII representation
std::string Grid::toASCII() const {
    std::ostringstream oss;
    std::ostringstream currentOss;

    oss << "\nGrid with Starting Orientations:\n";
    currentOss << "\nGrid with Current Orientations:\n";

    for (int i = 0; i < gridSize; ++i) {
        for (int j = 0; j < gridSize; ++j) {
            // Fetch the cell type and orientations
            GridCellType cellType = gridCells[i][j].type;
            Orientation startingOrientation = gridCells[i][j].startingOrientation;
            Orientation currentOrientation = gridCells[i][j].orientation;
            
            // For rotatable objects, apply rotation based on rotation factor
            if (cellType == GridCellType::Tunnel ||
                cellType == GridCellType::Bumper ||
                cellType == GridCellType::ActivatedBumper ||
                cellType == GridCellType::DirectionalBumper ||
                cellType == GridCellType::TriangleBumper ||
                cellType == GridCellType::Splitter) {
                
                int rotationFactor = gridCells[i][j].rotationFactor;
                if (rotationFactor > 0) {
                    std::cout << "Displaying " << GridCellTypeToString(cellType) << " at (" << i << "," << j
                              << ") with rotation factor " << rotationFactor << std::endl;
                }
                
                // Calculate current orientation by rotating starting orientation
                currentOrientation = startingOrientation;
                for (int r = 0; r < rotationFactor; r++) {
                    // Rotate 90 degrees clockwise
                    switch (currentOrientation) {
                        case Orientation::Horizontal:
                            currentOrientation = Orientation::Vertical;
                            break;
                        case Orientation::Vertical:
                            currentOrientation = Orientation::Horizontal;
                            break;
                        case Orientation::UpRight:
                            currentOrientation = Orientation::DownRight;
                            break;
                        case Orientation::DownRight:
                            currentOrientation = Orientation::UpRight;
                            break;
                        case Orientation::TopRight:
                            currentOrientation = Orientation::BottomRight;
                            break;
                        case Orientation::BottomRight:
                            currentOrientation = Orientation::BottomLeft;
                            break;
                        case Orientation::BottomLeft:
                            currentOrientation = Orientation::TopLeft;
                            break;
                        case Orientation::TopLeft:
                            currentOrientation = Orientation::TopRight;
                            break;
                        case Orientation::SplitterUp:
                            currentOrientation = Orientation::SplitterRight;
                            break;
                        case Orientation::SplitterRight:
                            currentOrientation = Orientation::SplitterDown;
                            break;
                        case Orientation::SplitterDown:
                            currentOrientation = Orientation::SplitterLeft;
                            break;
                        case Orientation::SplitterLeft:
                            currentOrientation = Orientation::SplitterUp;
                            break;
                        default:
                            break;
                    }
                }
            }
            
            // Helper function to get cell representation
            auto getCellRep = [](GridCellType type, Orientation orientation) -> std::string {
                switch (type) {
                    case GridCellType::Entry:
                        return "E ";

                    case GridCellType::Exit:
                        return "X ";

                    case GridCellType::Empty:
                        return "  ";

                    case GridCellType::InBallPath:
                        return "  ";

                    case GridCellType::Bumper:
                        if (orientation == Orientation::UpRight) {
                            return "╱ ";
                        } else if (orientation == Orientation::DownRight) {
                            return "╲ ";
                        }
                        break;

                    case GridCellType::Tunnel:
                        if (orientation == Orientation::Horizontal) {
                            return "= ";
                        } else if (orientation == Orientation::Vertical) {
                            return "||";
                        }
                        break;

                    case GridCellType::Teleporter:
                        return "* ";

                    case GridCellType::ActivatedBumper:
                        if (orientation == Orientation::UpRight) {
                            return "⧄ ";
                        } else if (orientation == Orientation::DownRight) {
                            return "⧅ ";
                        }
                        break;

                    case GridCellType::DirectionalBumper:
                        if (orientation == Orientation::TopRight) {
                            return "◹' ";
                        } else if (orientation == Orientation::TopLeft) {
                            return "◸' ";
                        } else if (orientation == Orientation::BottomRight) {
                            return "◿' ";
                        } else if (orientation == Orientation::BottomLeft) {
                            return "◺' ";
                        }
                        break;
                        
                    case GridCellType::TriangleBumper:
                        if (orientation == Orientation::TopRight) {
                            return "◹ ";
                        } else if (orientation == Orientation::TopLeft) {
                            return "◸ ";
                        } else if (orientation == Orientation::BottomRight) {
                            return "◿ ";
                        } else if (orientation == Orientation::BottomLeft) {
                            return "◺ ";
                        }
                        break;

                    case GridCellType::RotatorButton:
                        return "⟳ ";

                    case GridCellType::Wall:
                        return "█ ";

                    case GridCellType::Splitter:
                        switch (orientation) {
                            case Orientation::SplitterUp:
                                return "↑ ";
                            case Orientation::SplitterRight:
                                return "→ ";
                            case Orientation::SplitterDown:
                                return "↓ ";
                            case Orientation::SplitterLeft:
                                return "← ";
                            default:
                                return "? ";
                        }

                    default:
                        return "? ";
                }
                return "? ";
            };

            // Add cell representations to both grids
            oss << getCellRep(cellType, startingOrientation);
            currentOss << getCellRep(cellType, currentOrientation);
        }
        oss << "\n";
        currentOss << "\n";
    }

    // Combine both grids with a separator
    oss << "\n" << currentOss.str();
    return oss.str();
}

// Validation function to check exit positions
bool Grid::validateExitPositions() const {
    std::cout << "Validating exit positions..." << std::endl;
    
    for (int i = 0; i < gridSize; i++) {
        for (int j = 0; j < gridSize; j++) {
            if (gridCells[i][j].type == GridCellType::Exit) {
                Pos exitPos = {i, j};
                if (isWithinCenter(exitPos)) {
                    std::cout << "ERROR: Exit position (" << i << "," << j 
                              << ") is not on grid edge!" << std::endl;
                    return false;
                } else {
                    std::cout << "Valid exit position: (" << i << "," << j << ")" << std::endl;
                }
            }
        }
    }
    
    std::cout << "All exit positions are valid" << std::endl;
    return true;
}
