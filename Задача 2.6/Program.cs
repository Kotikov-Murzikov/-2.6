
int r = 6350; 
double a;
Console.Write("Введите высоту точки наблюдения над поверхностью Земли в километрах: ");
double e = Convert.ToDouble(Console.ReadLine());
a = Math.Sqrt(e * (e + 2 * r));
Console.WriteLine($"Расстояние до линии горизонта от точки наблюдения, находящаяся на высоте в {e} километров, равно: {a} км");