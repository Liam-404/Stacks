using System;

using System;
using System.Collections.Generic;

namespace Stacks_Garrison_Jonae
{
    class Program
    {
        static void Main(string[] args)
        {
            // Create an array of Card objects.
            Card[] cards = new Card[]
            {
                new Card("A", "Hearts"),
                new Card("2", "Clubs"),
                new Card("3", "Diamonds"),
                new Card("4", "Spades"),
                new Card("5", "Hearts"),
                new Card("6", "Clubs"),
                new Card("7", "Diamonds")
            };

            // Create a Card stack and push the cards from the array to it.
            Stack<Card> startingDeck = new Stack<Card>(cards);

            // Print the cards in the deck.
            Console.WriteLine("Cards in the deck:");
            foreach (Card card in startingDeck)
            {
                Console.WriteLine($"The {card.Number} of {card.Suit}!");
            }

            // Print the number of cards in the stack.
            Console.WriteLine($"Number of cards in the stack: {startingDeck.Count}");

            // Create a new Card list for the hand.
            List<Card> myHand = new List<Card>();

            // Add three different cards to the hand.
            myHand.Add(new Card("8", "Spades"));
            myHand.Add(new Card("9", "Clubs"));
            myHand.Add(new Card("10", "Hearts"));

            Console.WriteLine("Got any 8's?");

            // Add a card to the hand from the stack by popping it.
            if (startingDeck.Count > 0)
            {
                Card poppedCard = startingDeck.Pop();
                myHand.Add(poppedCard);
            }

            // Print the number of cards in the stack after popping.
            Console.WriteLine($"Number of cards in the stack after popping: {startingDeck.Count}");

            // Place one of the cards from the hand onto the stack.
            Card cardToPlace = myHand[0];
            startingDeck.Push(cardToPlace);

            // Delete the card that was placed from the hand.
            myHand.Remove(cardToPlace);

            // Print the cards in the deck after the changes.
            Console.WriteLine("Cards in the deck:");
            foreach (Card card in startingDeck)
            {
                Console.WriteLine($"The {card.Number} of {card.Suit}!");
            }
        }
    }
}