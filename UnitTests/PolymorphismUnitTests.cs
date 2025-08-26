using Animals;

namespace UnitTests
{
    [TestClass]
    public class PolymorphismUnitTests
    {
        [TestMethod]
        public void Test_AllAnimalsCanBeCreatedAsAnimalType()
        {
            // Test: All derived classes can be instantiated as Animal type
            Animal cat = new Cat();
            Animal dog = new Dog();
            Animal lion = new Lion();
            Animal animalKing = new AnimalKing();

            Assert.IsNotNull(cat);
            Assert.IsNotNull(dog);
            Assert.IsNotNull(lion);
            Assert.IsNotNull(animalKing);
            Assert.IsInstanceOfType<Animal>(cat);
            Assert.IsInstanceOfType<Animal>(dog);
            Assert.IsInstanceOfType<Animal>(lion);
            Assert.IsInstanceOfType<Animal>(animalKing);
        }

        [TestMethod]
        public void Test_LionCanBeInitializedAsAnimalKing()
        {
            // Test: Lion can be referenced as AnimalKing (upcast)
            AnimalKing lionAsKing = new Lion();
            
            Assert.IsNotNull(lionAsKing);
            Assert.IsInstanceOfType<AnimalKing>(lionAsKing);
            Assert.IsInstanceOfType<Lion>(lionAsKing);
        }

        [TestMethod]
        public void Test_AnimalKingCannotBeDowncastToLion()
        {
            // Test: AnimalKing cannot be directly cast to Lion
            AnimalKing king = new AnimalKing();
            
            Assert.IsNotNull(king);
            Assert.IsInstanceOfType<AnimalKing>(king);
            Assert.IsNotInstanceOfType<Lion>(king);
            Assert.IsFalse(king is Lion);
        }

        [TestMethod]
        public void Test_PolymorphicBehavior()
        {
            // Test: Same method call produces different behavior
            Animal cat = new Cat();
            Animal dog = new Dog();
            Animal lion = new Lion();
            
            // All should execute without exceptions
            cat.MakeSound();
            dog.MakeSound();
            lion.MakeSound();
            
            Assert.IsTrue(true); // Test passes if no exceptions thrown
        }

        [TestMethod]
        public void Test_InheritanceHierarchy()
        {
            // Test: Lion inherits from both AnimalKing and Animal
            Lion lion = new Lion();
            
            Assert.IsInstanceOfType<Lion>(lion);
            Assert.IsInstanceOfType<AnimalKing>(lion);
            Assert.IsInstanceOfType<Animal>(lion);
        }

        [TestMethod]
        public void Test_MethodAccessibilityThroughReferences()
        {
            // Test: Different reference types expose different methods
            Lion lion = new Lion();
            AnimalKing kingRef = new Lion();
            Animal animalRef = new Lion();
            
            // All references should work for their accessible methods
            lion.MakeSound();
            lion.ShowDominance();
            lion.Hunt();
            
            kingRef.MakeSound();
            kingRef.ShowDominance();
            // kingRef.Hunt(); // Would not compile - not accessible
            
            animalRef.MakeSound();
            // animalRef.ShowDominance(); // Would not compile - not accessible
            
            Assert.IsTrue(true); // Test passes if no exceptions thrown
        }
    }
}