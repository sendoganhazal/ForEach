// Implement the foreach statement

// Suppose you work for a manufacturing company. 
// The company needs you to complete an inventory of your warehouse to determine the number of products that are ready to ship. 
// In addition to the total number of finished products, 
// you need to report the number of finished products stored in each individual bin in your warehouse, along with a running total. 
// This running total will be used to create an audit trail so you can double-check your work and identify "shrinkage".


int[] inventory = { 200, 450, 700, 175, 250 }; // Create and initialize an array of int
int sum = 0; // Create a variable to hold the sum of the inventory
int bin = 0; // Create a variable to hold the current bin number

foreach (var items in inventory) // Add a foreach statement to iterate through the array
{
    sum += items; // Add the current item to the sum
    bin++; // Increment the bin number
   Console.WriteLine($"Bin {bin} = {items} items (Running total: {sum})"); // display the running total
}

Console.WriteLine($"We have {sum} items in inventory.");