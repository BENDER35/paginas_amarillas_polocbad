package badajoz.police;

public class ContactInfo {
    private String address;
    private String phone;
    private String email;
    private String schedule;

    public ContactInfo() {
        this.address = "";
        this.phone = "";
        this.email = "";
        this.schedule = "";
    }

    public String getAddress() { return address; }
    public void setAddress(String address) { this.address = address; }
    public String getPhone() { return phone; }
    public void setPhone(String phone) { this.phone = phone; }
    public String getEmail() { return email; }
    public void setEmail(String email) { this.email = email; }
    public String getSchedule() { return schedule; }
    public void setSchedule(String schedule) { this.schedule = schedule; }

    @Override
    public String toString() {
        return "ContactInfo{" +
                "address='" + address + '\'' +
                ", phone='" + phone + '\'' +
                ", email='" + email + '\'' +
                ", schedule='" + schedule + '\'' +
                '}';
    }
}