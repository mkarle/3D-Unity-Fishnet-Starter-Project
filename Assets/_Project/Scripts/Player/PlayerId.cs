public struct PlayerId
{
  public byte id;

  public PlayerId(byte id)
  {
    this.id = id;
  }

  public override string ToString() => id.ToString();
  public static bool operator ==(PlayerId a, PlayerId b) => a.id == b.id;
  public static bool operator !=(PlayerId a, PlayerId b) => a.id != b.id;

  public override bool Equals(object o) => (o is PlayerId e) ? this == e : false;
  public bool Equals(PlayerId o) => this == o;
  public override int GetHashCode() => id.GetHashCode();

}