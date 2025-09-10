  Console.WriteLine("Primer Numero");
  int primero = Int32.Parse(Console.ReadLine()); //esto sirve para meter datos y que esto lo lea
  Console.WriteLine("Segundo Numero");
  int segundo = Int32.Parse(Console.ReadLine());
  int suma = primero + segundo;
  int resta = primero - segundo;
  int multiplicacion = primero * segundo;
  int division = primero / segundo;


  Console.WriteLine("Que operacion quieres hacer? (suma, resta, multiplicacion, division)");
  string operacion = Console.ReadLine();
  if (operacion == "suma")
  {
      Console.WriteLine(suma);
  }
  else if (operacion == "resta")
  {
      Console.WriteLine(resta);
  }
  else if (operacion == "multiplicacion")
  {
      Console.WriteLine(multiplicacion);
  }
  else if (operacion == "division")
  {
      Console.WriteLine(division);
  }
  else
  {
      Console.WriteLine("Operacion no valida");
  }