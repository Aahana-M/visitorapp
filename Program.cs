Console.Write("-----------Welcome to VRINDA GARDENS-----------\n");
// name of visitor
Console.Write("Enter your name ");
string? f_name = Console.ReadLine();
string? l_name=  Console.ReadLine();

// age of visitor
Console.Write("Enter your age ");
if(int.TryParse(Console.ReadLine(), out int age)){
    if(age<0){
    Console.Write("Enter valid age!!");
}
else{
    Console.Write($"Age =  {age}");
}
}
else{
    Console.Write("Enter valid numeric age!!");
}

//no of visitors
Console.Write("No. of visitors:  ");
int.TryParse(Console.ReadLine(),out int num_visi);






// name validations
if(string.IsNullOrWhiteSpace(f_name)||string.IsNullOrWhiteSpace(l_name)){
    Console.Write("Name should not be empty!!");
}
else{
    Console.Write($" Name =  {f_name } {l_name}");
}

// age restrictions 
if(age<0){
    Console.Write("Enter valid age!!");
}
else{
    Console.Write($"Age =  {age}");
}
