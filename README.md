# Command Processor v1

## Introduction

A menu-driven console application built in C# that manages a hardware store product list held in fixed-capacity parallel arrays. Users can interact with the program through routed text commands to add, list, search, update, and remove products, calculate an order total with discount and tax, and convert decimal numbers to binary and hexadecimal.

The goal of this project was to build a clean command router and practice core C# control flow, parallel-array management, and reusable method design—including array compaction on removal and reusing earlier pricing logic as a dedicated method.

## Features

- **Menu-driven command router** — Runs a continuous loop with a `switch` statement that routes `ADD`, `LIST`, `FIND`, `UPDATE`, `REMOVE`, `TOTAL`, `CONVERT`, and `EXIT` commands to dedicated handler methods.
- **Fixed-capacity parallel arrays** — Stores product names, prices, and quantities in three parallel one-dimensional arrays (capacity 20) tracked by an active `itemCount`.
- **ADD with validation & duplicate prevention** — Checks array capacity before accepting input, validates numeric price and quantity, and checks for existing products first. If a product already exists, it directs the user to `UPDATE` instead of creating a duplicate.
- **LIST with aligned table output** — Handles an empty store gracefully and prints all active products in a column-aligned table with formatted prices.
- **FIND lookup helper** — Performs a case-insensitive search by product name and prints the matching item's details or a "Product not found" message.
- **REMOVE with array compaction** — Locates the item, shifts subsequent elements left across all three arrays so there are no gaps, clears the trailing slot, and decrements `itemCount`.
- **UPDATE existing products** — Reuses the lookup helper, validates replacement price and quantity, and updates entries in place without altering the total item count.
- **TOTAL pricing summary** — Extracts subtotal, percentage discount (8.50%), and tax (14.50%) calculations into a reusable method and prints an itemized receipt summary.
- **Binary & hexadecimal converter** — Validates a non-negative decimal integer and displays its binary and hexadecimal equivalents, including a manual remainder-loop binary conversion alongside built-in base conversion.

## Available Commands

| Command | Action |
|---|---|
| `ADD` | Add a new product (checks capacity, validates input, prevents duplicates) |
| `LIST` | Display all active products in an aligned table |
| `FIND` | Search for a product by name (case-insensitive) |
| `UPDATE` | Modify the price and quantity of an existing product |
| `REMOVE` | Delete a product and compact the arrays |
| `TOTAL` | Print item lines and the receipt summary with discount and tax |
| `CONVERT` | Convert a non-negative decimal integer to binary and hexadecimal |
| `EXIT` | Exit the program |

## How to Run

**Prerequisites:** [.NET SDK](https://dotnet.microsoft.com/download) installed on your machine.

1. Clone the repository:
   ```bash
   git clone git@github.com:JinwooXIgris/CommandProcessorV1.git
   cd CommandProcessorV1
Run the program:

bash
dotnet run CommandProcessorV1.cs
Enter a command from the menu when prompted.

Example Output
A sample console session showing the menu, product operations, and output formatting:

![Command Processor Version 1 example output](./screenshots/example-output.png)


Skills Demonstrated
By completing this project, I practiced and demonstrated:

Comparison operators and boolean expressions — Driving conditional checks for capacity limits, duplicate detection, and input validation.

Branching (if / else / switch-case) — Routing user commands cleanly through a central switch router and handling edge cases such as a full store or empty list.

Loops (while / do-while / for) — Keeping the command session running, rendering numbered lists, shifting arrays during removal, and converting numbers with a remainder loop.

One-dimensional parallel arrays — Managing related data across three synchronized arrays with a shared capacity and active count.

Numeral systems — Representing and converting between decimal, binary (base-2), and hexadecimal (base-16), including manual division-and-remainder conversion.

Methods and best practices — Separating each command into its own method, reusing lookup and pricing helpers instead of duplicating logic, and choosing parameters and return types intentionally (such as not needing ref for itemCount during in-place updates).

Formatted console output — Using composite alignment and currency formatting to keep tables and receipts readable.

Incremental Git workflow — Building and committing each handler and refactor step by step with structured commit messages.

Self-Reflection
What went well: Keeping the command router clean while each handler had a single responsibility, and reusing the FindProduct helper across UPDATE, REMOVE, and duplicate checks in ADD.

What was harder than expected: Managing parallel-array shifting during REMOVE without leaving gaps or stale trailing data, and thinking through when a parameter needs ref (changing an existing entry's price/quantity does not change itemCount, so it does not).

What I'd do differently next time: Consider replacing parallel arrays with a small Product class or list once the operations grow, while keeping arrays for exercises that specifically test index compaction.

What I want to learn next: Object-oriented structuring with classes and collections, and persisting data beyond a single run.

Acknowledgments
Built as part of my C# backend learning path.