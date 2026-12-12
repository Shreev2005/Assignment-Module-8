# Module 8 – xUnit Unit Testing

Run `dotnet test`.

The three scenarios explicitly listed in the assignment are tested. The assignment says “four scenarios” but only lists three; a fourth test is added for a negative original price because the provided `DiscountCalculator` explicitly rejects that input.

`[Fact]` marks each test. `Assert.Equal` checks the expected result, while `Assert.Throws<ArgumentException>` verifies invalid input behavior.
