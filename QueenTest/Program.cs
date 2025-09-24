

using System.Reflection.Metadata.Ecma335;

int[] data = new int[8];
int resultCount = 0;


data[0] = 0;
int index = 0;
int row = 1;
bool end = false;
while (row >= 0 && end == false)
{
    bool success = true;
    // 判斷列、對角
    for (int j = 0; j < row; j++) 
    {
        if (index == data[j] ||               
            index == data[j] - (row - j) ||   
            index == data[j] + (row - j)) 
        {
            success = false;
        }
    }

    if (success == false)
    {
        index++;
        if (index >= 8)
        {
            while (row != 0)
            {
                row--;
                index = data[row];
                index++;
                if (index < 8)
                {
                    break;
                }
                if (index == 8 && row == 0)
                {
                    end = true;
                    break;
                }

            }
        }
    }
    else
    {
        data[row] = index;
        row++;
        index = 0;
        if (row == 8)
        {
            resultCount++;
            Console.WriteLine("第 " + resultCount + " 種結果 (" + string.Join(",", data) + ")");
            print(data);
            while (row > 0)
            {
                row--;
                index = data[row];
                if (index < 7)
                {
                    index++;
                    break;
                }
            }
        }
    }
}

void print(int[] data) {
    
    for (int i = 0; i < 8; i++)
    {
        for (int j = 0; j < 8; j++)
        {
            if (data[i] == j) 
            {
                Console.Write("Q");
            }
            else
            {
                Console.Write(".");
            }
        }
        Console.WriteLine();
    }
    Console.WriteLine();
}

Console.WriteLine("請按 Enter 鍵離開...");
Console.ReadLine();