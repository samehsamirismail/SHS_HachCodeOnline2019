# SHS_HachCodeOnline2019

My solution to the Google Hash Code 2019 Online Qualification Round problem, "Photo slideshow", written in C# (.NET Framework 4.5.2).

## The problem

You get a list of photos. Each photo is horizontal (H) or vertical (V) and has a set of tags. A slide holds either one horizontal photo or two vertical photos, and its tags are the union of its photos' tags. Each photo can be used once at most.

Two neighboring slides score the smallest of three numbers: the tags they share, the tags only in the first slide, and the tags only in the second. The goal is a slideshow with the highest total score.

## Approach

The solver is greedy and runs in two steps.

1. Build slides. Photos are sorted by orientation, then by tag count (most first), then by their sorted tag list. Each horizontal photo becomes a slide, and vertical photos are paired in that order.
2. Order slides. Starting from the first slide, the solver looks at the next 1,000 unused slides and picks the one with the best transition score. It repeats until every slide is placed.

The 1,000-slide window keeps the large data sets fast enough to run, at some cost in score.

## Repository layout

```
SHS_HachCodeOnline2019/
├── HashCodeOnline.sln
├── HashCodeOnline/
│   ├── Program.cs          # Runs the solver on each data set and prints its score
│   ├── InputReader.cs      # Parses an input file into photos and tags
│   ├── Problem.cs          # Builds and orders the slides, writes the .out file
│   ├── Scorer.cs           # Checks an output file against the rules and scores it
│   └── a_example.txt ... e_shiny_selfies.txt   # The five official data sets
├── SourceCode/             # An earlier version of the solver
└── ou1/ ... ou19/          # Output files from successive runs during the contest, most with a zip of the source used
```

## Build and run

In Visual Studio, open `HashCodeOnline.sln` and run the project. The data sets are copied to the output folder on build.

With Mono on Linux or macOS:

```bash
cd HashCodeOnline
mcs -out:HashCodeOnline.exe -r:System.Core Program.cs InputReader.cs Problem.cs Scorer.cs Properties/AssemblyInfo.cs
mono HashCodeOnline.exe                      # all five data sets
mono HashCodeOnline.exe c_memorable_moments.txt   # one data set
```

Each run writes a `.out` file next to its input, checks it with the scorer and prints the score.

## Scores

Scores from the scorer in this repository. "This version" is a full run of the current code, which takes about 3.5 minutes on a laptop-class machine. "Best committed" is the best output file saved during the contest.

| Data set | This version | Best committed | From |
|---|---:|---:|---|
| A, example | 2 | 2 | ou19 |
| B, lovely landscapes | 24,699 | 63,441 | ou1 |
| C, memorable moments | 1,479 | 1,473 | ou19 |
| D, pet pictures | 376,666 | 336,643 | ou19 |
| E, shiny selfies | 341,586 | 341,487 | ou19 |
| Total | 744,432 | 743,046 | |

The ou19 run on its own scores 703,938. The files in ou4 break the slide rules and score nothing.
