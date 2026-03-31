
using Automatic_Exam_Timetable_Generation.Data;
using Automatic_Exam_Timetable_Generation.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Automatic_Exam_Timetable_Generation.Algorithms

{
    public class GeneticAlgorithm
    {
        public static Tuple<List<int>, List<int>> LocalDB { get; set; }
        private readonly AppDbContext _context;
        private readonly Random _random;

        public GeneticAlgorithm(AppDbContext context)
        {
            _context = context;
            _random = new Random();
        }



        public List<Solution> GenerateInitialPopulation(int populationSize)
        {
            var availableDates = _context.Dates.ToList(); // Materialize the Dates collection
            var shuffledDates = availableDates.OrderBy(d => _random.Next()).ToList(); // Shuffle dates
            var reservedDates = new List<Automatic_Exam_Timetable_Generation.Data.Entities.Date>();

            var population = new List<Solution>();

            for (int i = 0; i < populationSize; i++)
            {
                var solution = new Solution();
                solution.Assignments = new List<(int, int)>();

                int dateIndex = 0; // Keep track of the index in shuffledDates

                // Generate random assignments
                foreach (var course in _context.Courses)
                {
                    if (availableDates.Count() == 0)
                    {
                        var temp = new Automatic_Exam_Timetable_Generation.Data.Entities.Date[reservedDates.Count()];
                        reservedDates.CopyTo(temp);
                        availableDates = temp.ToList();
                        reservedDates.Clear();
                    }

                    // TODO: Add two lists for date balanced distribution

                    var r = _random.Next(availableDates.Count());

                    var dateId = availableDates[r].Id; //_context.Dates.Where(d => d == availableDates[r]).Select(d => d.Id).ToList()[0];

                    solution.Assignments.Add((course.Id, dateId));

                    reservedDates.Add(availableDates[r]);
                    availableDates.RemoveAt(r);
                }

                population.Add(solution);
            }

            return population;
        }








        public Solution Crossover(Solution parent1, Solution parent2)
        {
            var offspring = new Solution();
            offspring.Assignments = new List<(int, int)>();

            // Apply crossover point
            int crossoverPoint = _random.Next(0, parent1.Assignments.Count);

            // Inherit assignments from parent1 up to the crossover point
            for (int i = 0; i < crossoverPoint; i++)
            {
                offspring.Assignments.Add(parent1.Assignments[i]);
            }

            // Inherit assignments from parent2 after the crossover point
            for (int i = crossoverPoint; i < parent2.Assignments.Count; i++)
            {
                offspring.Assignments.Add(parent2.Assignments[i]);
            }

            return offspring;
        }




        public void Mutate(Solution solution, double mutationRate)
        {
            foreach (var index in Enumerable.Range(0, solution.Assignments.Count))
            {
                var assignment = solution.Assignments[index];

                if (_random.NextDouble() < mutationRate)
                {
                    int randomDateId = _random.Next(1, _context.Dates.Count() + 1);
                    solution.Assignments[index] = (assignment.Item1, randomDateId);
                }
            }
        }




        public double EvaluateFitness(Solution solution)
        {
            double conflectStudents = 0.0;
            double totalStudents = 0.0;


            foreach (var assignment in solution.Assignments)
            {
                // Retrieve the list of student ids enrolled in courses scheduled for the same date
                var studentIdsWithExamsOnDate = _context.Courses
                    .Where(course => course.DateId == assignment.dateId || (assignment.dateId == null && course.DateId == null))
                    .SelectMany(course => course.Enrollments.Select(enrollment => enrollment.StudentId))
                    .ToList();

                // Group student ids by their occurrence count
                var studentGroups = studentIdsWithExamsOnDate.GroupBy(studentId => studentId).ToList();
                totalStudents += studentGroups.Count();

                foreach (var group in studentGroups)
                {
                    // Check if any student has more than one exam at the same time
                    if (group.Count() > 1)
                    {
                        // Penalize solutions where a student has more than one exam at the same time
                        conflectStudents++;

                    }
                }
            }

            // If no student has more than one exam at the same time, set fitness to 1.0
            solution.Fitness = 1.0 - (conflectStudents / totalStudents);
            return solution.Fitness;
        }







        public void UpdateCoursesWithSchedule(Solution solution)
        {
            foreach (var assignment in solution.Assignments)
            {
                var course = _context.Courses.Find(assignment.Item1);
                course.DateId = assignment.Item2;
            }

            _context.SaveChanges();
        }


        public void deleteData()
        {
            var data = _context.Courses.Where(c => c.DateId != null).ToList();
            foreach (var course in data)
            {
                course.DateId = null;
            }
            _context.SaveChanges();
        }






        public bool RunGeneticAlgorithm(int populationSize, int generations, double mutationRate)
        {
            var population = GenerateInitialPopulation(populationSize);
            bool solutionValid = false;

            for (int i = 0; i < generations; i++)
            {
                // Evaluate fitness of each solution
                foreach (var solution in population)
                {
                    UpdateCoursesWithSchedule(solution);
                    EvaluateFitness(solution);
                    deleteData();

                }

                // Sort population by fitness (descending order)
                population = population.OrderByDescending(s => s.Fitness).ToList();

                // Update best solution if valid
                var bestSolution = population.First();
                if (bestSolution.Fitness == 1.0)
                {
                    UpdateCoursesWithSchedule(bestSolution);
                    solutionValid = true;
                    break;
                }

                // Select top solutions for crossover
                var selectedParents = population.Take(populationSize / 2).ToList();

                // TODO: Check to ensure that parents count is even

                // Generate offspring using crossover
                var offspring = new List<Solution>();

                for (int j = 0; j < selectedParents.Count - 1; j += 2)
                {
                    var child1 = Crossover(selectedParents[j], selectedParents[j + 1]);
                    var child2 = Crossover(selectedParents[j + 1], selectedParents[j]);
                    offspring.Add(child1);
                    offspring.Add(child2);
                }

                // Mutate offspring
                foreach (var child in offspring)
                {
                    Mutate(child, mutationRate);
                }

                // Replace worst solutions with offspring
                population.RemoveRange(populationSize / 2, (populationSize / 2) - 1);
                population.AddRange(offspring);
            }



            if (solutionValid)
            {
                Console.WriteLine("********\n\n\n");
                Console.WriteLine("Database updated");
                Console.WriteLine("\n\n\n********\n\n\n");
                //Console.WriteLine("\n\n\n");


                var students = _context.Students.Include(s => s.Enrollments).ToList();
                foreach (var student in students)
                {
                    Console.WriteLine(student.Name);
                    Console.WriteLine();
                    var courses = student.Enrollments.Select(e => e.Course);

                    foreach (var course in courses)
                    {
                        _context.Entry(course).Reference(c => c.Date).Load();
                        Console.WriteLine($"Course Name : {course.Name}    ,    Date  :  {course.Date.DateTimeValue.ToString("yyyy - M - d     HH : mm")}  ");
                    }

                    Console.WriteLine("\n\n");
                }

                // test of bool type
                return true;
            }
            else
            {
                Console.WriteLine("********\n\n\n");
                Console.WriteLine("Solution is not valid");
                Console.WriteLine("\n\n\n********\n\n\n");

                //test of bool type
                return false;
            }
        }

    }






    public class Solution
    {
        public List<(int courseId, int dateId)> Assignments { get; set; }
        public double Fitness { get; set; }
    }


}





