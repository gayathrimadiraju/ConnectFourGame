
namespace Connect4Game;

class ConnectFour
{
    private static char[,] _board = new char[6,7];
    static char _currentPlayer = 'X';
    static void Main()
    {
        while (true)
        {
            InitializeBoard();
            
            PlayGame();
            
            Console.WriteLine("Do you want to play again? Y/N");
            string? again = Console.ReadLine()?.ToLower() ;
            if (again == "y") break;
        }
 
    }
    static void InitializeBoard()
    {
        for(int r=0;r<6;r++)
        for (int c = 0; c < 7; c++)
        {
            _board[r,c] = ' ';
        }
    }
    
    static void PlayGame()
    {
        int moves = 0;

        while (true)
        {
            PrintBoard();
            Console.WriteLine($"Player {_currentPlayer}, Choose column (0-6) : ");

            int col;
            if ((!int.TryParse(Console.ReadLine(), out col) || col < 0 || col > 6))
            {
                Console.WriteLine("Invalid column. Try again.");
                continue;
            }

            int row = GetAvailableRow(col);
            if (row == -1)
            {
                Console.WriteLine("Column is full! Choose another.");
                continue;
            }

            _board[row, col] = _currentPlayer;
            moves++;

            if (CheckWinner(row, col, _currentPlayer))
            {
                PrintBoard();
                Console.WriteLine($"Player {_currentPlayer} wins!");
                break;
            }

            if (moves == 42)
            {
                PrintBoard();
                Console.WriteLine("Game Draw!");
                break;
            }
            
            _currentPlayer = (_currentPlayer == 'X') ? 'O' : 'X';

        }
    }

    static void PrintBoard()
    {
        Console.Clear();
        Console.WriteLine("0 1 2 3 4 5 6");
        Console.WriteLine("-----------------------");

        for (int r = 5; r >= 0; r--)
        {
            for(int c=0; c<7; c++)
            {
                Console.Write($"| {_board[r, c]}");
            }
            Console.WriteLine("|");
        }
        Console.WriteLine("-----------------------");
    }

    static int GetAvailableRow(int col)
    {
        for (int r = 0; r < 6; r++)
        {
            if (_board[r, col] == ' ')
            {
                return r;
            }
           
        }
        return -1;
    }

    static bool CheckWinner(int row, int col, char symbol)
    {
        return CheckDirection(row,col,0,1,symbol) || 
               CheckDirection(row,col,1,0,symbol) || 
               CheckDirection(row,col,1,1,symbol) ||
               CheckDirection(row,col,1,-1,symbol);
    }
    
    static bool CheckDirection(int row, int col,int dr,int dc,char symbol)
    {
        int count = 1;
        int r = row + dr;
        int c = col + dc;
        while (IsInside(r,c) && _board[r,c] == symbol)
        {
            count++;
            r += dr;
            c += dc;
        }

        r = row - dr;
        c = col - dc;

        while (IsInside(r, c) && _board[r, c] == symbol)
        {
            count++;
            r -= dr;
            c -= dc;
        }

        return count >= 4;
    }

    static bool IsInside(int row, int col)
    {
        return row >= 0 && row < 6 && col >= 0 && col < 7;
    }
}