#include <iostream>
#include <ctime>
#include <cmath>

using namespace std;


class Stos
{
    int top;
    int* elements;
    int length;

public:
  
    Stos() 
    {  
        cout << "konstruktor bezparametrowy: " << this<<endl;

    }

    Stos(int length) 
    {
        this->elements = new int[length];
        this->top = -1;
        this->length = length;
        cout << "konstruktor z parametrem: " << this << endl;
    }

    ~Stos()
    {
        delete[] elements;
        cout << "destruktor: " << this << endl;

    }

    void destroy()
    {
        delete[] elements;
    }

    bool isFull()
    {
        return length <= top + 1;
    }

    void push(int value)
    {
        if (isFull())
        {
            cout << "Stack overflow" << endl;
            return;
        }
        elements[++(top)] = value;
        cout << elements[top] << endl;
    }

    int pop()
    {
        if (top == -1)
        {
            cout << "Stack underflow" << endl;
            return -1;
        }
        return elements[(top)--];
    }

    int Top()
    {
        return elements[top];
    }


    bool isEmpty()
    {
        return top == -1;
    }
};

void f(Stos &s, int a) {
    s.push(a);
}

int main()
{
    Stos s1(4);
    f(s1, 2);
    
    //s1.push(3);
    // 
    // 
    //cout << "Hello World!\n";
}
