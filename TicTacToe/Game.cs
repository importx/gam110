using System;
using System.Collections.Generic;

/*
*	The game should be played by two players on at least a 3x3 grid.
*	    Drawn by drawBoard() method
*	Players should be able to place their respective marker of X or O on a given tile, taking turns making moves.
*	    Functionality handled by playGame() method
*	There should be clear instructions for how a player chooses a grid space for their marker.
*	    Instructions provided in greetPlayer() method
*	The game should maintain a scoreboard across multiple games.
*	    Displayed in checkContinuePlaying() method
*	The game’s board state should be displayed and updated after each player’s turn.
*	    Checked after each player’s turn in playGame() method
*	Winning conditions: The first player to get three of their symbols in a horizontal, vertical, or diagonal row should win the game. After the game ends, the game should prompt the players to either start a rematch or exit.
*	    Checked by checkWinCondition() method
*	Draw conditions: If all nine grid spaces are filled and no player achieves a winning condition, the game should end in a draw.
*	    Checked by checking if validTileCoordinates.Count == 0
 */
class Game
{
    private static bool isPlaying = true;
    private static List<string> validTileCoordinates = new List<string> { "00", "01", "02", "10", "11", "12", "20", "21", "22" };
    private static string[,] winCon = new string[8, 3]
    {
        { "00", "01", "02" },
        { "10", "11", "12" },
        { "20", "21", "22" },
        { "00", "10", "20" },
        { "01", "11", "21" },
        { "02", "12", "22" },
        { "00", "11", "22" },
        { "02", "11", "20" }

    };
    private static Player pX = new Player("X");
    private static Player pO = new Player("O");


    static void Main()
    {
        do
        {
            greetPlayer();
            drawBoard();
            playGame();
        } while (isPlaying);
    }

    // Greets the player and explains the rules of the game
    static void greetPlayer()
    {
        Console.WriteLine("Welcome to Tic Tac Toe!");
        Console.WriteLine("The game is played on a 3x3 grid.");
        Console.WriteLine("Players take turns placing their marker (X or O) on the grid.");
        Console.WriteLine("The first player to get three of their markers in a row (horizontally, vertically, or diagonally) wins!");
        Console.WriteLine("If all nine spaces are filled and no player has won, the game ends in a draw.");
        Console.WriteLine("To make a move, enter the coordinates of the tile you want to place your marker on (e.g., '00' for the top-left corner).");
        Console.WriteLine("Let's start the game!");
    }

    // Draws the game board and displays the current state of the game
    static void drawBoard()
    {
        Console.WriteLine("Current Board State:");
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                string tile = $"{i}{j}";
                if (pX.Tiles.Contains(tile))
                {
                    Console.Write("[X]");
                }
                else if (pO.Tiles.Contains(tile))
                {
                    Console.Write("[O]");
                }
                else
                {
                    Console.Write("[ ]");
                }
            }
            Console.WriteLine();
        }
    }

    // Checks if players want to continue playing after a game ends.
    static void checkContinuePlaying()
    {
        Console.WriteLine($"Player X Score: Wins - {pX.Score["wins"]}, Losses - {pX.Score["losses"]}, Ties - {pX.Score["ties"]}");
        Console.WriteLine($"Player O Score: Wins - {pO.Score["wins"]}, Losses - {pO.Score["losses"]}, Ties - {pO.Score["ties"]}");
        Console.WriteLine("Do you want to play again? (y/n)");
        string input = Console.ReadLine();
        if (input.ToLower() == "y")
        {
            isPlaying = true;
            validTileCoordinates = new List<string> { "00", "01", "02", "10", "11", "12", "20", "21", "22" };
            pX.Tiles.Clear();
            pO.Tiles.Clear();
        }
        else
        {
            isPlaying = false;
            Console.WriteLine("Thanks for playing!");
        }
    }

    // Starts the game loop and handles player turns
    static void playGame()
    {
        pX.Active = true;
        pO.Active = false;
        while (isPlaying)
        {
            // Player X's turn
            if (pX.Active)
            {
                Console.WriteLine("Player X, it's your turn. Enter the coordinates of the tile you want to place your marker on:");
                string xMove = Console.ReadLine();
                if (validTileCoordinates.Contains(xMove))
                {
                    validTileCoordinates.Remove(xMove);
                    pX.Tiles.Add(xMove);
                    drawBoard();
                    if (checkWinCondition("X"))
                    {
                        Console.WriteLine("Player X wins!");
                        checkContinuePlaying();
                        break;
                    }

                    else if (validTileCoordinates.Count == 0)
                    {
                        Console.WriteLine("The game ends in a draw!");
                        pX.Score["ties"]++;
                        pO.Score["ties"]++;
                        checkContinuePlaying();
                        break;
                    }
                }
                else
                {
                    Console.WriteLine("Invalid move. Please try again.");
                    drawBoard();
                    continue;
                }
            }
            pX.Active = false;
            pO.Active = true;
            if (pO.Active)
            {
                // Player O's turn
                Console.WriteLine("Player O, it's your turn. Enter the coordinates of the tile you want to place your marker on:");
                string oMove = Console.ReadLine();
                if (validTileCoordinates.Contains(oMove))
                {
                    validTileCoordinates.Remove(oMove);
                    pO.Tiles.Add(oMove);
                    drawBoard();
                    if (checkWinCondition("O"))
                    {
                        Console.WriteLine("Player O wins!");
                        checkContinuePlaying();
                        break;
                    }
                    else if (validTileCoordinates.Count == 0)
                    {
                        Console.WriteLine("The game ends in a draw!");
                        pX.Score["ties"]++;
                        pO.Score["ties"]++;
                        checkContinuePlaying();
                        break;
                    }
                }
                else
                {
                    Console.WriteLine("Invalid move. Please try again.");
                    drawBoard();
                    continue;
                }

            }
            pX.Active = true;
            pO.Active = false;
            // Check for winning condition
            static bool checkWinCondition(string playerMarker)
            {
                if (playerMarker == "X")
                {
                    // Go through each winning combination
                    for (int win = 0; win < winCon.GetLength(0); win++)
                    {
                        bool allTilesFound = true;

                        // Check each tile in this winning combination
                        for (int tile = 0; tile < winCon.GetLength(1); tile++)
                        {
                            if (!pX.Tiles.Contains(winCon[win, tile]))
                            {
                                allTilesFound = false;
                                break;
                            }
                        }

                        // All three tiles were found
                        if (allTilesFound)
                        {
                            pX.Score["wins"]++;
                            pO.Score["losses"]++;
                            return true;
                        }
                    }
                }
                else if (playerMarker == "O")
                {
                    // Go through each winning combination
                    for (int win = 0; win < winCon.GetLength(0); win++)
                    {
                        bool allTilesFound = true;

                        // Check each tile in this winning combination
                        for (int tile = 0; tile < winCon.GetLength(1); tile++)
                        {
                            if (!pO.Tiles.Contains(winCon[win, tile]))
                            {
                                allTilesFound = false;
                                break;
                            }
                        }

                        // All three tiles were found
                        if (allTilesFound)
                        {
                            pO.Score["wins"]++;
                            pX.Score["losses"]++;
                            return true;
                        }
                    }
                }
                return false;
            }
        }
    }
}
