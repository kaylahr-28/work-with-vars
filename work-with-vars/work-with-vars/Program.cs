OperatorExamples();

void OperatorExamples()
{
    // declares variable and sets it to 3
    int width = 3;

    // ++ operator increments variable (adds 1)
    width++;

    // declare 2 or more int vars to hold numbers &
    // use + and * operators to  add/multiply values
    int height = 2 + 4;
    int area = width * height;
    Console.WriteLine(area);

    // checks condition first then performs/skips loop
    while (area < 20)
    {
        height++;
        area = width * height;
    }

    // executes once and then checks condition
    do
    {
        width--;
        area = width * height;
    } while (area > 25);



    // declare string vars, use + to join them tgthr
    string result = "The area";
    result = result + " is " + area;
    Console.WriteLine(result);

    // boolean var is either true or false
    bool truthValue = true;
    Console.WriteLine(truthValue);
}

TryAnIf();
TrySomeLoops();
TryAnIfElse();

void TryAnIf()
{
    int someValue = 4;
    string name = "Bobbo Jr.";
    if ((someValue == 3) && (name == "Joe"))
    {
        Console.WriteLine("x is 3 and the name is Joe");
    }
    Console.WriteLine("this line runs no matter what!");
}

void TrySomeLoops()
{
    int count = 0;
    while (count < 10)
    {
        count = count + 1;
    }

    for (int i = 0; i < 5; i++)
    {
        count = count - 1;
    }

    Console.WriteLine("the answer is " + count);
}

void TryAnIfElse()
{
    int x = 5;
    if (x == 10)
    {
        Console.WriteLine("x must be 10!");
    }
    else
    {
        Console.WriteLine("x is not 10..");
    }
}