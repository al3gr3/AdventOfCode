using (var solver = PositionSolver.FromLines(File.ReadAllLines("TextFile1.txt")))
{
    solver.Locate("SHOVEL");
    solver.Locate("X");
}