    
    
        Console.WriteLine("enter value A: ");
        double a = double.Parse(Console.ReadLine());
        Console.WriteLine("enter value B: ");
        double b = double.Parse(Console.ReadLine());
        int choice = -1;
       
        while(choice!= 0){
            Console.WriteLine("Select option: \n[0] Exit \n[1] Add \n[2]Minus ");
                choice = int.Parse(Console.ReadLine());
        if(choice == 1){
                //add
                double result = Function.addition(a,b);
                Console.WriteLine($"result is {a} + {b} is {result}");
        }else if(choice == 2){
                double result = Function.minus(a,b);
                Console.WriteLine($"result for {a} - {b} is {result}");
        }
        else
        {
                Console.WriteLine($"error Exiting now...");
                choice = 0;
        }


        }

