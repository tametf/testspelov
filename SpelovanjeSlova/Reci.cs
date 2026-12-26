// SPDX-License-Identifier: GPL-3.0-or-later
namespace SpelovanjeSlova;

// Jedna reč: naziv i putanja do slike
public record Rec(string Naziv, string Slika);

public static class Reci
{
    // Rečnik: slovo -> niz reči koje počinju tim slovom
    public static readonly Dictionary<char, Rec[]> PoSlovu = new()
    {
        ['A'] =
        [
            new("Apple", "/images/apple.svg"),
            new("Ant", "/images/ant.svg"),
            new("Airplane", "/images/airplane.svg"),
            new("Alligator", "/images/alligator.svg"),
        ],
        ['B'] =
        [
            new("Ball", "/images/ball.svg"),
            new("Banana", "/images/banana.svg"),
            new("Bear", "/images/bear.svg"),
            new("Book", "/images/book.svg"),
        ],
        ['C'] =
        [
            new("Cat", "/images/cat.svg"),
            new("Car", "/images/car.svg"),
            new("Cake", "/images/cake.svg"),
            new("Cow", "/images/cow.svg"),
        ],
        ['D'] =
        [
            new("Dog", "/images/dog.svg"),
            new("Duck", "/images/duck.svg"),
            new("Door", "/images/door.svg"),
            new("Drum", "/images/drum.svg"),
        ],
        ['E'] =
        [
            new("Elephant", "/images/elephant.svg"),
            new("Egg", "/images/egg.svg"),
            new("Eagle", "/images/eagle.svg"),
            new("Ear", "/images/ear.svg"),
        ],
        ['F'] =
        [
            new("Fish", "/images/fish.svg"),
            new("Frog", "/images/frog.svg"),
            new("Flower", "/images/flower.svg"),
            new("Fox", "/images/fox.svg"),
        ],
        ['G'] =
        [
            new("Giraffe", "/images/giraffe.svg"),
            new("Grapes", "/images/grapes.svg"),
            new("Guitar", "/images/guitar.svg"),
            new("Gift", "/images/gift.svg"),
        ],
        ['H'] =
        [
            new("House", "/images/house.svg"),
            new("Horse", "/images/horse.svg"),
            new("Hat", "/images/hat.svg"),
            new("Heart", "/images/heart.svg"),
        ],
        ['I'] =
        [
            new("Ice", "/images/ice.svg"),
            new("Island", "/images/island.svg"),
            new("Insect", "/images/insect.svg"),
            new("Ivy", "/images/ivy.svg"),
        ],
        ['J'] =
        [
            new("Juice", "/images/juice.svg"),
            new("Jeans", "/images/jeans.svg"),
            new("Jellyfish", "/images/jellyfish.svg"),
            new("Jar", "/images/jar.svg"),
        ],
        ['K'] =
        [
            new("Key", "/images/key.svg"),
            new("Kite", "/images/kite.svg"),
            new("Koala", "/images/koala.svg"),
            new("Kangaroo", "/images/kangaroo.svg"),
        ],
        ['L'] =
        [
            new("Lion", "/images/lion.svg"),
            new("Lemon", "/images/lemon.svg"),
            new("Leaf", "/images/leaf.svg"),
            new("Lamp", "/images/lamp.svg"),
        ],
        ['M'] =
        [
            new("Monkey", "/images/monkey.svg"),
            new("Moon", "/images/moon.svg"),
            new("Mouse", "/images/mouse.svg"),
            new("Mushroom", "/images/mushroom.svg"),
        ],
        ['N'] =
        [
            new("Nose", "/images/nose.svg"),
            new("Nest", "/images/nest.svg"),
            new("Notebook", "/images/notebook.svg"),
            new("Nut", "/images/nut.svg"),
        ],
        ['O'] =
        [
            new("Orange", "/images/orange.svg"),
            new("Owl", "/images/owl.svg"),
            new("Octopus", "/images/octopus.svg"),
            new("Onion", "/images/onion.svg"),
        ],
        ['P'] =
        [
            new("Penguin", "/images/penguin.svg"),
            new("Pig", "/images/pig.svg"),
            new("Pizza", "/images/pizza.svg"),
            new("Pencil", "/images/pencil.svg"),
        ],
        ['Q'] =
        [
            new("Queen", "/images/queen.svg"),
            new("Question", "/images/question.svg"),
            new("Quiet", "/images/quiet.svg"),
            new("Quarter", "/images/quarter.svg"),
        ],
        ['R'] =
        [
            new("Rabbit", "/images/rabbit.svg"),
            new("Rocket", "/images/rocket.svg"),
            new("Rainbow", "/images/rainbow.svg"),
            new("Robot", "/images/robot.svg"),
        ],
        ['S'] =
        [
            new("Sun", "/images/sun.svg"),
            new("Star", "/images/star.svg"),
            new("Snake", "/images/snake.svg"),
            new("Strawberry", "/images/strawberry.svg"),
        ],
        ['T'] =
        [
            new("Tiger", "/images/tiger.svg"),
            new("Tree", "/images/tree.svg"),
            new("Train", "/images/train.svg"),
            new("Turtle", "/images/turtle.svg"),
        ],
        ['U'] =
        [
            new("Umbrella", "/images/umbrella.svg"),
            new("Unicorn", "/images/unicorn.svg"),
            new("Up", "/images/up.svg"),
            new("UFO", "/images/ufo.svg"),
        ],
        ['V'] =
        [
            new("Violin", "/images/violin.svg"),
            new("Volcano", "/images/volcano.svg"),
            new("Van", "/images/van.svg"),
            new("Vest", "/images/vest.svg"),
        ],
        ['W'] =
        [
            new("Whale", "/images/whale.svg"),
            new("Watermelon", "/images/watermelon.svg"),
            new("Watch", "/images/watch.svg"),
            new("Wolf", "/images/wolf.svg"),
        ],
        ['X'] =
        [
            new("X-ray", "/images/x-ray.svg"),
            new("Xylophone", "/images/xylophone.svg"),
        ],
        ['Y'] =
        [
            new("Yo-yo", "/images/yo-yo.svg"),
            new("Yarn", "/images/yarn.svg"),
            new("Yacht", "/images/yacht.svg"),
        ],
        ['Z'] =
        [
            new("Zebra", "/images/zebra.svg"),
            new("Zero", "/images/zero.svg"),
            new("Zombie", "/images/zombie.svg"),
        ],
    };
}
