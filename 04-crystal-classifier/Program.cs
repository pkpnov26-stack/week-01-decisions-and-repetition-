int energy = 20;
string classification = "";

if (energy < 40)

{
    classification = "Low";
}

else if (energy <= 70)

{
    classification = "Medium";
}

else 

{
    classification = "High";
}


    Console.WriteLine($"Classification: {classification}"); 
