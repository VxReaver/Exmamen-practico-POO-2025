using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Examen_Practico_2025_Gabriel_Kuuk.Program;
using static Examen_Practico_2025_Gabriel_Kuuk.Program.Serie;


namespace Examen_Practico_2025_Gabriel_Kuuk
{
    internal class Program
    {
       
        
            static void Main()
            {
            Rutina miRutina = new Rutina();

            // 2. Crear los 3 movimientos
            MovimientoEspecializado pulldown = new MovimientoEspecializado(
                "Pulldown",
                GrupoMuscular.Espalda,
                MusculoPrincipal.Lats
            );

            MovimientoEspecializado curlBiceps = new MovimientoEspecializado(
                "Curl de Bíceps",
                GrupoMuscular.Brazo,
                MusculoPrincipal.Biceps
            );

            Movimiento hiperextensiones = new Movimiento(
                "Hiperextensiones",
                GrupoMuscular.Espalda
            );

            // 3. Crear serie para Pulldown con peso objetivo 40, 8 repeticiones, 2 sets
            Serie seriePulldown = new Serie(pulldown, 40, 8, 2);

            // 4. Obtener el segundo set y modificar su peso a 45
            Set segundoSet = seriePulldown.ObtenerSet(2);
            segundoSet.Peso = 45;

            // Crear otras series para los demás movimientos
            Serie serieCurl = new Serie(curlBiceps, 50, 12, 3);
            Serie serieHiper = new Serie(hiperextensiones, 0, 15, 2);

            // Agregar las series a la rutina
            miRutina.AgregarElemento(seriePulldown);
            miRutina.AgregarElemento(serieCurl);
            miRutina.AgregarElemento(serieHiper);

            // Imprimir la rutina original
            Console.WriteLine("=== Rutina Original ===\n");
            miRutina.Imprimir();

            // 5. Crear una nueva rutina progresada
            Rutina rutinaProgresada = miRutina.Progresar();

            // Imprimir la rutina progresada
            Console.WriteLine("\n=== Rutina Progresada ===\n");
            rutinaProgresada.Imprimir();

        }



    
       

public enum GrupoMuscular
    {
        Brazo,
        Espalda
    }

    public enum MusculoPrincipal
    {
        Biceps,
        Lats,
        Trapecios
    }

    public enum CategoriaElemento
    {
        Resistencia,
        Cardio
    }

        public class Movimiento
    {
        private static int _ultimoId = 0;
        public int Id { get; }
        private readonly string _nombre;
        public string Nombre => _nombre;
        public GrupoMuscular GrupoMuscular { get; set; }

        public Movimiento(string nombre, GrupoMuscular grupoMuscular)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                throw new ArgumentException("El nombre del movimiento no puede ser nulo ni espacios en blanco.");
            }

            Id = GenerarNuevoId();
            _nombre = nombre;
            GrupoMuscular = grupoMuscular;
        }

        private static int GenerarNuevoId()
        {
            _ultimoId++;
            return _ultimoId;
        }

        public virtual void MostrarDescripcion()
        {
            Console.WriteLine($"{Id} - {Nombre}");
            Console.WriteLine($"Grupo muscular: {GrupoMuscular}");
        }
    }

    
    public class MovimientoEspecializado : Movimiento
    {
        public MusculoPrincipal MusculoPrincipal { get; set; }

        public MovimientoEspecializado(string nombre, GrupoMuscular grupoMuscular, MusculoPrincipal musculoPrincipal)
            : base(nombre, grupoMuscular)
        {
            MusculoPrincipal = musculoPrincipal;
        }

        public override void MostrarDescripcion()
        {
            base.MostrarDescripcion(); // Mostrar lo que ya hace Movimiento
            Console.WriteLine($"Músculo principal: {MusculoPrincipal}");
        }
    }

        public abstract class ElementoRutina
        {
            public CategoriaElemento Categoria { get; }

            protected ElementoRutina(CategoriaElemento categoria)
            {
                Categoria = categoria;
            }

            public abstract void Imprimir();
            public abstract ElementoRutina Progresar();
        }

        
        public abstract class ElementoResistencia : ElementoRutina
        {
            
            public abstract int Volumen { get; }

            
            private static int _maxRepeticiones = 12;
            private static int _minRepeticiones = 6;

            public static int MaxRepeticiones
            {
                get => _maxRepeticiones;
                set
                {
                    if (value < 1)
                        throw new ArgumentException("Las repeticiones máximas no pueden ser menores a 1.");
                    _maxRepeticiones = value;
                }
            }

            public static int MinRepeticiones
            {
                get => _minRepeticiones;
                set
                {
                    if (value < 1)
                        throw new ArgumentException("Las repeticiones mínimas no pueden ser menores a 1.");
                    _minRepeticiones = value;
                }
            }
            protected ElementoResistencia() : base(CategoriaElemento.Resistencia) { }
        }

public class Set
    {
        
        public double Peso { get; set; }

        
        public int Repeticiones { get; set; }

      
        public bool Hecho { get; private set; }

        
        public Set(double peso, int repeticiones)
        {
            if (repeticiones < 1)
                throw new ArgumentException("El número de repeticiones debe ser al menos 1.");

            Peso = peso;
            Repeticiones = repeticiones;
            Hecho = false; 
        }

        
        public void MarcarHecho()
        {
            Hecho = true;
        }

        public override string ToString()
        {
            return $"Set: {Repeticiones} repeticiones con {Peso} kg. Hecho: {Hecho}";
        }
    }


        public class Serie : ElementoResistencia
        {
            public Movimiento Movimiento { get; set; }
            public double PesoObjetivo { get; set; }
            public int Repeticiones { get; set; }


            private List<Set> sets;





            public int NumeroSets => sets.Count;

            // Constructor
            public Serie(Movimiento movimiento, double pesoObjetivo, int repeticiones, int numeroSets)
            {
                if (movimiento == null)
                    throw new ArgumentNullException(nameof(movimiento));
                if (repeticiones < 1)
                    throw new ArgumentException("El número de repeticiones debe ser al menos 1.");
                if (numeroSets < 1)
                    throw new ArgumentException("El número de sets debe ser al menos 1.");

                Movimiento = movimiento;
                PesoObjetivo = pesoObjetivo;
                Repeticiones = repeticiones;


                sets = new List<Set>();


                for (int i = 0; i < numeroSets; i++)
                {
                    AñadirSet();
                }
            }


            public void AñadirSet()
            {
                Set nuevoSet = new Set(PesoObjetivo, Repeticiones);
                sets.Add(nuevoSet);
            }

            public Set ObtenerSet(int numero)
            {
                if (numero < 1 || numero > NumeroSets)
                    throw new ArgumentOutOfRangeException(nameof(numero), "Número de set inválido.");

                return sets[numero - 1]; // Ajuste a índice 0
            }

            public override void Imprimir()
            {
                Console.WriteLine($"Movimiento: {Movimiento.Nombre}");
                Console.WriteLine($"Número de sets: {NumeroSets}");
                Movimiento.MostrarDescripcion();

                for (int i = 0; i < NumeroSets; i++)
                {
                    Set s = ObtenerSet(i + 1);
                    Console.WriteLine($"Set {i + 1}: {s.Peso} kgs por {s.Repeticiones} repeticiones");
                }
            }


            public override int Volumen => sets.Sum(s => (int)(s.Peso * s.Repeticiones));

            public override ElementoRutina Progresar()
            {
                int nuevasReps;
                double nuevoPeso;

                if (Repeticiones >= MaxRepeticiones)
                {
                    nuevasReps = MinRepeticiones;
                    nuevoPeso = PesoObjetivo * 1.10;
                }
                else
                {
                    nuevasReps = Repeticiones + 1;
                    nuevoPeso = PesoObjetivo;
                }


                Serie nuevaSerie = new Serie(Movimiento, nuevoPeso, nuevasReps, NumeroSets);

                return nuevaSerie;
            }

public class Rutina
    {
        private List<ElementoRutina> elementos;

        
        public Rutina()
        {
            elementos = new List<ElementoRutina>();
        }

        
        public void AgregarElemento(ElementoRutina elemento)
        {
            if (elemento == null)
                throw new ArgumentNullException(nameof(elemento));

            elementos.Add(elemento);
        }

        
        public Rutina Progresar()
        {
            Rutina nuevaRutina = new Rutina();

            foreach (var elemento in elementos)
            {
                ElementoRutina elementoProgresado = elemento.Progresar();
                nuevaRutina.AgregarElemento(elementoProgresado);
            }

            return nuevaRutina;
        }


                public void Imprimir()
                {
                    Console.WriteLine("=== Rutina ===");
                    int volumenTotal = 0;

                    for (int i = 0; i < elementos.Count; i++)
                    {
                        Console.WriteLine($"\nElemento {i + 1}:");
                        elementos[i].Imprimir();

                        // Solo sumar el volumen si el elemento es de resistencia
                        if (elementos[i] is ElementoResistencia resistencia)
                        {
                            volumenTotal += resistencia.Volumen;
                        }
                    }

                    Console.WriteLine($"\nVolumen total de la rutina (solo resistencia): {volumenTotal}");
                }

            }




        }

    }












}

