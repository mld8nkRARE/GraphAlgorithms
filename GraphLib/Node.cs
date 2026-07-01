
namespace GraphLib
{
    public class Node
    {
        public int Id { get; set; }

        public Node(int id)
        {
            Id = id;
        }

        public override bool Equals(object obj)
        {
            return obj is Node other && Id == other.Id;
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }
    }
}
