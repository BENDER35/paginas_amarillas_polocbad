package badajoz.police;

public class ReferencePerson {
    private String name;
    private String role;
    private String phone;

    public ReferencePerson() {
        this.name = "";
        this.role = "";
        this.phone = "";
    }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getRole() { return role; }
    public void setRole(String role) { this.role = role; }
    public String getPhone() { return phone; }
    public void setPhone(String phone) { this.phone = phone; }

    @Override
    public String toString() {
        return "ReferencePerson{" +
                "name='" + name + '\'' +
                ", role='" + role + '\'' +
                ", phone='" + phone + '\'' +
                '}';
    }
}