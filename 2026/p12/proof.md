# Why the recursive `Letters` maze has the same topology as the `Walls` maze

## Definitions

- `C(R)` is the set of side pairs that can be passed through the `Walls` maze of room `R`. These are the keys of `R.Connections`.
- `M₀(R)` is the `Walls` maze of `R`.
- `Mₖ(R)` is the `Letters` grid of `R` where every cell is replaced by `Mₖ₋₁(letter)`.
- `Conn(M)` is the set of side pairs that are connected inside the maze `M`. Two sides are connected when a path joins their entrance cells.

By definition, `Conn(M₀(R)) = C(R)`.

## Claim

For every room `R` and every `k ≥ 0`:

```
Conn(Mₖ(R)) = Conn(M₀(R))
```

Only connectivity is claimed. Path lengths differ on every level, which is why `Connections` stores lengths and the wave in `Program.cs` multiplies counts.

## Assumptions

All of them are checked in code: `Room.Solve()` checks 1 and 2, `Room.AssertIsIsomorphic()` checks 3.

1. All rooms are squares of the same odd size.
2. Every `Walls` maze has exactly one open cell on each border side, in the middle. All other border cells are `#`.
3. The `Letters` grid of every room is isomorphic to its `Walls` maze. Treat each letter cell as a block that can be crossed between exactly the side pairs in `C(letter)`. The `Letters` maze then connects exactly the side pairs in `C(R)`, and it has a single entrance on each side, in the middle.

## Two facts used by the proof

**Fact A. `Mₖ(S)` has the same shape as a `Walls` maze: one entrance on each side, in the middle.**
For `k = 0` this is assumption 2. For larger `k`, the only border cells of `Mₖ(S)` that are open come from the border of the `Letters` grid. By assumption 3 only the middle cell of each side opens outward, and by induction the entrance of that sub-maze is in its middle.

**Fact B. Neighbouring blocks meet only at their entrances.**
All blocks have the same size and their entrances are at index `size / 2`. So the right entrance of the left block (`x = last`, `y = mid`) is next to the left entrance of the right block (`x = 0`, `y = mid`), and vertically likewise. All other border cells are walls, so nothing else connects across a boundary.

## Proof

**Base case (`k = 1`).**
`M₁(R)` is the `Letters` grid of `R` where each cell is a block that can be crossed between exactly the side pairs `C(letter)`. `AssertIsIsomorphic` computes, for all six glyphs, whether the `Letters` maze connects the corresponding two sides, and it requires that this set equals `Connections.Keys`. Therefore:

```
Conn(M₁(R)) = C(R) = Conn(M₀(R))
```

**Inductive step (`k ≥ 2`).**
Assume `Conn(Mₖ₋₁(S)) = Conn(M₀(S)) = C(S)` for every room `S`. By Fact A and Fact B, `Mₖ(R)` is the same `Letters` grid as in the base case, where each cell is a block that can be crossed between exactly the side pairs `C(letter)`. That is the same relation as in the base case, so:

```
Conn(Mₖ(R)) = Conn(M₁(R)) = Conn(M₀(R))
```

∎

## Notes

- The relation `C(R)` is the connectivity of four entrance points, so it is transitive. If `┐` and `┌` hold in a block, then `─` holds as well, and the model never needs a path through three sides.
- A path that enters a block and leaves it through the same side adds no new connectivity, so backtracking is harmless.
- The argument holds for every finite `k`, so it also holds for the infinite fractal.
