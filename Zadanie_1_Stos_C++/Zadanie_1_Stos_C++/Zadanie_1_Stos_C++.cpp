#include <iostream>
#include <ctime>
#include <cmath>

using namespace std;

struct stos
{
    int top;
    int* elements;
    int length;
};


stos init(int length)
{
    stos s;
    s.elements = new int[length];
    s.length = length;
    s.top = -1;
    return s;
}

void destroy(stos* s)
{
    free(s);
}

bool isFull(stos* s)
{
    return s->length <= s->top + 1;
}

void push(stos* s, int value)
{
    if (isFull(s))
    {
        cout << "Stack overflow" << endl;
        return;
    }
    s->elements[++(s->top)] = value;
    cout << s->elements[s->top] << endl;
}

int pop(stos* s)
{
    if (s->top == -1)
    {
        cout << "Stack underflow" << endl;
        return -1;
    }
    return s->elements[(s->top)--];
}

int top(stos* s)
{
    return (s->elements[s->top]);
}


bool isEmpty(stos* s)
{
    return s->top == -1;
}

int main()
{
    srand(time(NULL));
    int Size = rand() % 5 + 3;
    struct stos s = init(Size);
    for (int i = 0; i < Size; i++)
    {
        push(&s, rand() % 10 + 1);
    }
    while (1)
    {
        int p = pop(&s);
        if (p == -1)
            break;
        else
            cout << p << endl;

    }

    return 0;
}

