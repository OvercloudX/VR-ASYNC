# GameManager System

This project implements a turn-based game system in Unity, where players interact with blocks, record their movements, and replay them. The `GameManager` class orchestrates the gameplay, including player actions, object interactions, and game state transitions.

## Overview

The `GameManager` script is the central controller for the game. It manages:
- Player turns
- Object recording and replaying
- Game state transitions (e.g., starting, playing, changing seats and ending)
- Displaying temporary messages to players
- Determining the winner

The game involves two players who interact with objects (`trophees`, `blocks`, `cannons`, and `bullets`) in a turn-based manner. Players protect their objects during their turn and attempt to destroy the opponent's objects during the cannon phase.

## Gameplay Flow

### Game Start:
- The game begins with the player being respawned at the starting point.
- The turn counter (`turn`) is initialized.

### Turn Phases:
1. **Recording Phase**:
   - Players' actions are recorded using the `CubeMove2` script.
   - Temporary messages guide players (e.g., "Protect your objects!").
2. **Cannon Phase**:
   - Players attempt to destroy the opponent's objects.
   - Actions are recorded and stopped after the phase ends.
3. **Replay Phase**:
   - After changing player, a quick visual recap is given to the player
   - Recorded actions are replayed for visualization.

### Game End:
- The game ends when one player destroys all the opponent's `trophees`.
- Fireworks are displayed, and the winner is announced.

## Key Components

### GameManager
The `GameManager` class is responsible for:
- Managing player turns and phases
- Controlling object recording and replaying
- Displaying messages using the `DisplayTemporaryText` script
- Determining the winner based on the state of `trophees`

### CubeMove2
The `CubeMove2` script handles:
- Recording object movements and rotations
- Replaying recorded movements
- Stopping recording and replaying

### DisplayTemporaryText
The `DisplayTemporaryText` script displays temporary messages to players and manages fade-out effects.