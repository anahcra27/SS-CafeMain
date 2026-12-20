
import { useState, type FormEvent, type ChangeEvent } from "react";
import "./BookTable.css";

// OLD LOCAL API URL (kept for reference)
// const BOOKING_API = "https://localhost:5000/gatewaymenu/BookATable";

// NEW RENDER API URL
const API_BASE_URL =
  import.meta.env.VITE_API_BASE_URL ||
  "https://ss-cafemainapi.onrender.com";

const BOOKING_API = `${API_BASE_URL}/gatewaymenu/BookATable`;

interface BookingFormData {
  name: string;
  email: string;
  phoneNumber: string;
  message: string;
}

function BookTable() {
  const [formData, setFormData] = useState<BookingFormData>({
    name: "",
    email: "",
    phoneNumber: "",
    message: "",
  });

  const [loading, setLoading] = useState(false);
  const [dialogOpen, setDialogOpen] = useState(false);
  const [responseMessage, setResponseMessage] = useState("");
  const [isSuccess, setIsSuccess] = useState(false);
  const [isLoginRequired, setIsLoginRequired] = useState(false);

  const handleChange = (
    e: ChangeEvent<HTMLInputElement | HTMLTextAreaElement>
  ) => {
    const { name, value } = e.target;

    setFormData((previous) => ({
      ...previous,
      [name]: value,
    }));
  };

  const handleSubmit = async (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();

    // Check whether the user is logged in
    const token = localStorage.getItem("token");

    if (!token) {
      setIsLoginRequired(true);
      setIsSuccess(false);
      setResponseMessage(
        "Please login to submit your booking details."
      );
      setDialogOpen(true);
      return;
    }

    setLoading(true);

    try {
      const response = await fetch(BOOKING_API, {
        method: "POST",
        headers: {
          "Content-Type": "application/json",
          Authorization: `Bearer ${token}`,
        },
        body: JSON.stringify(formData),
      });

      const responseText = await response.text();

      let result: any = {};

      try {
        result = responseText ? JSON.parse(responseText) : {};
      } catch {
        result = { message: responseText };
      }

      console.log("Booking Request:", formData);
      console.log("Booking API Status:", response.status);
      console.log("Booking API Response:", result);

      if (!response.ok) {
        throw new Error(
          result?.message ||
            result?.title ||
            JSON.stringify(result) ||
            "Unable to submit your booking."
        );
      }

      setIsSuccess(true);
      setIsLoginRequired(false);
      setResponseMessage(
        result?.message || "Booking added successfully."
      );

      setDialogOpen(true);

      setFormData({
        name: "",
        email: "",
        phoneNumber: "",
        message: "",
      });
    } catch (error) {
      console.error("Booking submission error:", error);

      setIsSuccess(false);
      setIsLoginRequired(false);
      setResponseMessage(
        error instanceof Error
          ? error.message
          : "Something went wrong. Please try again."
      );

      setDialogOpen(true);
    } finally {
      setLoading(false);
    }
  };

  const closeDialog = () => {
    setDialogOpen(false);
    setResponseMessage("");
    setIsLoginRequired(false);
  };

  return (
    <section className="booking-section" id="book">
      <div className="booking-heading">
        <h1 className="booking-outline">BOOKING</h1>
        <h2 className="booking-title">Reserve A Table</h2>
      </div>

      <form className="booking-form" onSubmit={handleSubmit}>
        <input
          type="text"
          name="name"
          placeholder="Name"
          value={formData.name}
          onChange={handleChange}
          required
        />

        <input
          type="email"
          name="email"
          placeholder="Email"
          value={formData.email}
          onChange={handleChange}
          required
        />

        <input
          type="tel"
          name="phoneNumber"
          placeholder="Number"
          value={formData.phoneNumber}
          onChange={handleChange}
          required
        />

        <textarea
          name="message"
          placeholder="Message"
          rows={5}
          value={formData.message}
          onChange={handleChange}
          required
        />

        <button
          type="submit"
          className="booking-btn"
          disabled={loading}
        >
          {loading ? "Submitting..." : "Send Message"}
        </button>
      </form>

      {dialogOpen && (
        <div className="booking-dialog-overlay">
          <div
            className="booking-dialog"
            role="alertdialog"
            aria-modal="true"
          >
            <h3>
              {isLoginRequired
                ? "Login Required"
                : isSuccess
                ? "Booking Successful"
                : "Booking Failed"}
            </h3>

            <p>{responseMessage}</p>

            <button
              type="button"
              className="booking-dialog-btn"
              onClick={closeDialog}
            >
              OK
            </button>
          </div>
        </div>
      )}
    </section>
  );
}

export default BookTable;
