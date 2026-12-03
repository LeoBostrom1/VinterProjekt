


while (true)
{


  int livePlace;

  while (true)
  {

    // Skriver ut alternativ för vart man ska vill bosätta sig

    Console.WriteLine("Dag 1!");
    Console.WriteLine("Vart vill du sätta upp ditt camp?");
    Console.WriteLine("1 Ängen");
    Console.WriteLine("2 Grottan");
    Console.WriteLine("3 Tätskogen");
    Console.WriteLine("Skriv sifftan för där du vill bo!");
    string live = Console.ReadLine();

    // Kollar så att det faktikst går att skriva en siffra 
    bool success = int.TryParse(live, out livePlace);
    if (success == true)
    {
      if (0 < livePlace && livePlace < 4)
      {
        break;
      }
      else
      {
        Console.WriteLine("Du måste skriva en siffra som en av alternativen har!");
      }
    }
    if (success == false)
    {
      Console.WriteLine("Du måste skriva ett gilltigt tal!");
    }






  }

  //Skriver ut ett medelandet om de olika ställena

  if (livePlace == 1)
  {
    Console.WriteLine("Du valde ängen! Ett bra vall men kan lätt få slut på mat!");
    Console.WriteLine("Du bör alltså se till att du har mat!");
    option();
  }
  else if (livePlace == 2)
  {
    Console.WriteLine("Du valde Grottan! Ett lite mer risky vall men du kommer lättare kunna hålla dig varm!");
    Console.WriteLine("Se upp det! Det kanske inte bara är du som tycker att grottan är en bra plats!");
    option();

  }
  else if (livePlace == 3)
  {
    Console.WriteLine("Du vadle tätskogen! High risk High reward!");
    Console.WriteLine("Något kanske är efter dig vi får se!");
    option();
    int n = numb(5);
    if (n == 1)
    {
      Console.WriteLine(n);
    }
  }

  Console.ReadLine();







  break;

}

//Skapar en metod för vilka val man kan göra varje dag 
static void option()
{
  List<string> options = ["Utforska", "plocka bär", "tända brasa", "samla material", "jaga"];

  Console.WriteLine("Vad vill du göra idag?");
  for (int i = 0; i < options.Count; i++)
  {
    Console.WriteLine($"{i + 1} {options[i]}");
  }

}

// skapar en metod för en tryparse  

static int numb(int max)
{
  string choose;
  Console.WriteLine("Skriv in en siffra!");

  while (true)
  {
    
    choose = Console.ReadLine();

    bool succses = int.TryParse(choose, out int result);

    if (succses && result > 0 && result <= max)
    {
      return result;
    }
    else
    {
      Console.WriteLine("Du måste skriva en gilltig siffra!");
    }
  }
}
