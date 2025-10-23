# 🧩 1. File Word Frequency Analyzer

### Goal

Implement a service that reads a text file and returns the most frequent words.

### Description

Create a console app or Web API endpoint that:

Accepts a local file path or a URL to a .txt file.

Reads the entire file (asynchronously if possible).

Counts how many times each word appears.

Returns (or prints) the top N most frequent words and their counts.

### Example
```C#
For input text:

Hello world, hello developer world.
```
```C#
Output:

hello: 2
world: 2
developer: 1
```

### Bonus

Ignore punctuation and make it case-insensitive.

Allow a query parameter minLength to filter out short words.

Cache results to avoid reprocessing the same file twice.

### ▶️ Running the Program
1.	Clone the repository.
2.	Open the solution in Visual Studio.
3.	Open the terminal and navigate to the project directory.
	1. To run the console app:
		- Execute `dotnet run --path "path/to/your/file.txt" --topN 5 --minLength 3`
		- Execute `dotnet run -- https://raw.githubusercontent.com/qualified/challenge-data/master/words_alpha.txt 10 5`