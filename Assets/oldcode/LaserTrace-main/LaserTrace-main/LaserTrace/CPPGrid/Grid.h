#ifndef GRID_H
#define GRID_H

#include <vector>
#include <iostream>
#include <set>
#include <list>
#include <string>
#include <utility>
#include <random>
#include "GridCell.h"
#include <unordered_map>

// Type alias for position in the grid (row, column)
using Pos = std::pair<int, int>;

// Forward declare TeleporterPair
struct TeleporterPair {
    Pos first;
    Pos second;
    int index;
};

struct PosHash {
    std::size_t operator()(const Pos& pos) const {
        return std::hash<int>()(pos.first) ^ (std::hash<int>()(pos.second) << 1);
    }
};

class Grid {
public:
    int gridSize;                                   
    int minObjects;                                 
    int maxObjects;                                 
    Pos entryPos;
    std::vector<GridCellType> objectTypes;          
    std::vector<std::vector<GridCell>> gridCells;   
    std::set<Pos> openPositions;  // track open positions
    std::set<Pos> occupiedPositions;  // track occupied positions
    std::vector<std::pair<Pos, Pos>> orderedPosList;  // track order of positions reached in grid traversal, now as pairs
    std::vector<std::pair<Pos, Pos>> splitPathList;  // track split paths as pairs of positions
    std::set<int> usedIndices;
    static const int MAX_INDICES = 4;  // Maximum number of unique symbols for teleporters (0-4 for 5 pairs)
    
    // Constructor
    Grid(int size, int minObjects, int maxObjects, std::vector<GridCellType> objectTypes);

    // Destructor
    ~Grid() {
//            std::cout << "C++: Grid destroyed, clearing orderedPosList" << std::endl;
//            orderedPosList.clear();
        }

    // Generates the grid dynamically
    void generateGrid(std::vector<GridCellType> objectTypes, int attempt = 0);

    std::string toASCII() const;

    Pos getEntryPosition();
    
    std::vector<std::pair<Pos, Pos>> getOrderedPosList();
    std::vector<std::pair<Pos, Pos>> getSplitPathList() { return splitPathList; }

    Orientation getViableOrientation(GridCellType type);

    Direction getNewDirection(GridCellType type, Direction currentDirection, 
                        Orientation orientation, const Pos& pos, int rotatorCount);

    // Helper function to count objects in the grid and return unique types
    std::pair<int, std::set<GridCellType>> countObjectsInGrid() const;

private:
    mutable std::mt19937 rng;
    int getRandomInt(int min, int max) const;
    
    static const int MAX_GENERATION_ATTEMPTS = 50;
    // Helper functions
    void addPositionToOrderedPosList(Pos position, Pos secondaryPosition = Pos(-1, -1));  // Modified to handle pairs
    void initializeGrid();
    void reset();
    std::string DirectionToString(Direction dir) const;
    Direction getStartingDirection(const Pos& entryPos) const;
    bool isWithinBounds(const Pos& pos) const;
    std::vector<Pos> findOpenPositions(const Pos& currentPos, Direction currentDirection);
    Pos getNextPosition(const Pos& currentPos, Direction direction) const;
    bool isWithinCenter(const Pos& pos) const;
    void initializeOpenPositions();
    void updateOpenPositions(const Pos& currentPos, Direction currentDirection);
    void removePosition(const Pos& pos);  // Helper to remove a position from openPositions
    bool isPotentialNewObjectValid(Pos nextPos, Pos potentialPos, Direction currentDirection) const;
    int getNextAvailableTeleporterIndex();
    void addDummyObjects(std::vector<GridCellType> objectTypes, int numDummyObjects);
    void initializeDirectionMaps();
    void handleCellInteraction(int row, int col, Direction incomingDirection);
    void handleSplitter(int row, int col, Direction incomingDirection, int& rotatorCount, bool& hasSplitter);

    // Helper function to handle a single path
    void handlePath(Pos& currentPos, Direction& currentDirection, 
                   const std::vector<GridCellType>& objectTypes,
                   std::set<GridCellType>& usedObjectTypes,
                   std::vector<TeleporterPair>& teleporterPairs,
                   int& objectsPlaced,
                   int& rotatorCount,
                   bool& hasSplitter);

    // Helper functions for grid generation
    void placeInitialObject(const Pos& currentPos, Direction currentDirection, 
                          const std::vector<GridCellType>& filteredTypes,
                          std::set<GridCellType>& usedObjectTypes,
                          std::vector<TeleporterPair>& teleporterPairs,
                          int& objectsPlaced,
                          int rotatorCount);
                          
    void placeTeleporterPair(const Pos& selectedPos, GridCellType type,
                           std::vector<TeleporterPair>& teleporterPairs,
                           int& objectsPlaced);
                           
    void placeRegularObject(const Pos& pos, GridCellType type, Orientation orientation, int& objectsPlaced, Direction currentDirection);
    
    bool tryPlaceObjectDuringPath(const Pos& nextPos, Direction nextDirection,
                                const std::vector<GridCellType>& filteredTypes,
                                std::set<GridCellType>& usedObjectTypes,
                                std::vector<TeleporterPair>& teleporterPairs,
                                int& objectsPlaced,
                                int rotatorCount,
                                bool& hasSplitter);
                                
    bool validateGridGeneration(const Pos& entryPos, const Pos& exitPos,
                              const std::set<GridCellType>& usedObjectTypes,
                              const std::vector<GridCellType>& filteredTypes,
                              int objectsPlaced);
                              
    void processSplitPath(Pos& currentPos, Direction& currentDirection,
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
                         int minObjectsPerPath);
                         
    void handleSplitterPathCompletion(Pos& currentPos, bool& pathComplete, 
                                    int pathObjectsPlaced, int minObjectsPerPath,
                                    Direction& currentDirection,
                                    std::set<Pos>& visitedPositions);
                                    
    void printSplitterDebugInfo(int iterationCount, int objectsPlaced, 
                              int primaryObjectsPlaced, int secondaryObjectsPlaced,
                              size_t splitStartIndex);
                              
    void printSubPathSummaries(size_t splitStartIndex);
    
    void initializeSplitterCell(int row, int col, Direction incomingDirection);
    std::pair<Direction, Direction> getSplitDirections(Direction incomingDirection);
    
    // Helper vectors to track split paths separately
    std::vector<Pos> primarySplitPath;
    std::vector<Pos> secondarySplitPath;
    
    // Validation function to check exit positions
    bool validateExitPositions() const;
};

#endif // GRID_H
