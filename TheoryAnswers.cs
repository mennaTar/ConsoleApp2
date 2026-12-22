
namespace SmartDeliverySystem
{
    // ==========================================================
    //  Part 01 - Theoretical Questions (answers kept as regions)
    // ==========================================================
    internal static class TheoryAnswers
    {
        #region Q1 - Object Copying
        // a) What happens when you assign one object variable to another?
        //    Only the reference (the address) is copied. Both variables
        //    then point to the SAME object in the heap.
        //
        // b) Does it create a new object?
        //    No. No new object is created, only a second reference to
        //    the existing one. A change made through one variable is
        //    visible through the other.
        //
        // c) Copying an object vs copying its reference:
        //    - Copying the reference: two variables -> one object.
        //    - Copying the object: a new object is created in memory
        //      with its own copy of the data (two variables -> two objects).
        #endregion

        #region Q2 - Shallow Copy vs Deep Copy
        // a) Shallow Copy: creates a new object and copies the fields of the
        //    original into it (MemberwiseClone). Value types are copied by value.
        //
        // b) Deep Copy: creates a new object AND recursively creates new
        //    copies of every object it references, so nothing is shared.
        //
        // c) Shallow Copy + reference-type members: only the reference is
        //    copied, so the original and the copy point to the SAME inner object.
        //
        // d) Deep Copy + reference-type members: a new inner object is created
        //    for the copy, so the original and the copy are fully independent.
        //
        // e) Deep Copy is safer when the copy will be modified independently.
        //    Example: copying a Shipment to create a return shipment with a
        //    different DeliveryAddress; with a Shallow Copy, changing the
        //    copy's address would also change the original shipment's address.
        #endregion

        #region Q3 - Static Members
        // a) Static field: belongs to the TYPE, not to any object; there is
        //    exactly one copy shared by all objects. An instance field belongs
        //    to each object, so every object has its own copy.
        //
        // b) Static method: belongs to the type and is called with the class
        //    name (Shipment.GetTotalShipmentsCreated()). It has no "this", so it
        //    cannot directly access instance members; it needs an object reference.
        //
        // c) Static constructor: a parameterless constructor with no access
        //    modifier used to initialize static data. It runs automatically
        //    once, before the first instance is created or any static member
        //    is accessed. It cannot be called manually.
        //
        // d) Static class: a class marked "static" that contains only static
        //    members. You cannot create an object from it (no new) and it
        //    cannot be inherited.
        #endregion

        #region Q4 - Extension Methods
        // a) Extension method: a static method that can be called as if it were
        //    an instance method of an existing type, without modifying or
        //    inheriting from that type.
        //
        // b) The "this" keyword before the first parameter:
        //    public static string GetSummary(this Shipment shipment)
        //
        // c) In a static class (non-generic and not nested).
        //
        // d) No. It is a normal static method outside the class, so it only
        //    sees the public (and internal) members of the extended type.
        #endregion

        #region Q5 - Partial Classes and Partial Methods
        // a) Partial class: one class whose definition is split across two or
        //    more parts using the "partial" keyword; the compiler merges them.
        //
        // b) Reasons: better organization of big classes, several developers
        //    working on different files, and keeping generated code separate
        //    from hand-written code.
        //
        // c) Partial method: a method declared in one part of a partial class
        //    (partial void Name();) and optionally implemented in another part.
        //    It works like a hook/event point.
        //
        // d) If there is no implementation, the compiler removes the
        //    declaration and every call to it. No error and no runtime cost.
        #endregion
    }
}