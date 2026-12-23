
import { useEffect, useState } from "react";
import type { ChangeEvent, FormEvent } from "react";
import { Star, Quote, Plus, Pencil, Trash2, X } from "lucide-react";
import { Swiper, SwiperSlide } from "swiper/react";
import { Pagination, Autoplay } from "swiper/modules";

import "swiper/css";
import "swiper/css/pagination";
import "./Reviews.css";

interface Review {
  id: number;
  name: string;
  image: string;
  review: string;
  rating: number;
}

interface ReviewForm {
  UserName: string;
  UserImagePath: string;
  Comment: string;
  Rating: number;
}

// OLD LOCAL API URL
// const API_URL = "https://localhost:5000/gatewaymenu/Review";

// RENDER API URL
const API_BASE_URL =
  import.meta.env.VITE_API_BASE_URL ||
  "https://ss-cafemainapi.onrender.com";

const API_URL = `${API_BASE_URL}/gatewaymenu/Review`;

// Load existing local asset images for older reviews
const reviewImages = import.meta.glob(
  "/src/assets/*",
  {
    eager: true,
    query: "?url",
    import: "default",
  }
) as Record<string, string>;

const getReviewImage = (imageName: string) => {
  if (!imageName) return "/placeholder.png";

  if (/^https?:\/\//i.test(imageName)) {
    return imageName;
  }

  const fileName = imageName.split(/[\\/]/).pop()?.trim();

  const imagePath = Object.keys(reviewImages).find(
    (path) =>
      path.split("/").pop()?.toLowerCase() ===
      fileName?.toLowerCase()
  );

  return imagePath
    ? reviewImages[imagePath]
    : "/placeholder.png";
};

function Reviews() {
  const [reviews, setReviews] = useState<Review[]>([]);

  const [userRole, setUserRole] = useState(
    () => localStorage.getItem("role") || ""
  );

  const [isModalOpen, setIsModalOpen] = useState(false);
  const [editingId, setEditingId] = useState<number | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");

  const [selectedImage, setSelectedImage] = useState<File | null>(null);
  const [selectedImagePreview, setSelectedImagePreview] = useState("");

  const [formData, setFormData] = useState<ReviewForm>({
    UserName: "",
    UserImagePath: "",
    Comment: "",
    Rating: 5,
  });

  const isAdmin = userRole.trim().toLowerCase() === "admin";

  // Create and clean up the selected image preview
  useEffect(() => {
    if (!selectedImage) {
      setSelectedImagePreview("");
      return;
    }

    const previewUrl = URL.createObjectURL(selectedImage);
    setSelectedImagePreview(previewUrl);

    return () => {
      URL.revokeObjectURL(previewUrl);
    };
  }, [selectedImage]);

  // Update role after login/logout
  useEffect(() => {
    const updateUserRole = () => {
      setUserRole(localStorage.getItem("role") || "");
    };

    window.addEventListener("authChanged", updateUserRole);
    window.addEventListener("storage", updateUserRole);

    return () => {
      window.removeEventListener("authChanged", updateUserRole);
      window.removeEventListener("storage", updateUserRole);
    };
  }, []);

  // GET all reviews
  const fetchReviews = async () => {
    try {
      const response = await fetch(API_URL);

      if (!response.ok) {
        throw new Error("Unable to fetch reviews.");
      }

      const result = await response.json();

      const data = Array.isArray(result)
        ? result
        : result.data ?? result.Data ?? [];

      const formattedReviews: Review[] = data.map((item: any) => ({
        id: item.Id ?? item.id,
        name: item.UserName ?? item.userName ?? "",
        image: item.UserImagePath ?? item.userImagePath ?? "",
        review: item.Comment ?? item.comment ?? "",
        rating: item.Rating ?? item.rating ?? 5,
      }));

      setReviews(formattedReviews);
    } catch (err) {
      console.error("Review Fetch Error:", err);
      setError("Unable to load reviews. Please check your API.");
    }
  };

  useEffect(() => {
    fetchReviews();
  }, []);

  // Open Add Review modal
  const handleAdd = () => {
    setEditingId(null);
    setError("");
    setSelectedImage(null);

    setFormData({
      UserName: "",
      UserImagePath: "",
      Comment: "",
      Rating: 5,
    });

    setIsModalOpen(true);
  };

  // Open Edit Review modal
  const handleEdit = (review: Review) => {
    setEditingId(review.id);
    setError("");
    setSelectedImage(null);

    setFormData({
      UserName: review.name,
      UserImagePath: review.image,
      Comment: review.review,
      Rating: review.rating,
    });

    setIsModalOpen(true);
  };

  // Select customer image
  const handleImageChange = (
    e: ChangeEvent<HTMLInputElement>
  ) => {
    const file = e.target.files?.[0] || null;

    if (file && !file.type.startsWith("image/")) {
      setError("Please select a valid image file.");
      e.target.value = "";
      return;
    }

    setError("");
    setSelectedImage(file);
  };

  // ADD / UPDATE Review using multipart/form-data
  const handleSave = async (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();

    if (!formData.UserName.trim() || !formData.Comment.trim()) {
      setError("Please enter customer name and comment.");
      return;
    }

    if (editingId === null && !selectedImage) {
      setError("Please select a customer image.");
      return;
    }

    try {
      setLoading(true);
      setError("");

      const token = localStorage.getItem("token");

      const formDataToSend = new FormData();

      formDataToSend.append(
        "Id",
        String(editingId ?? 0)
      );

      formDataToSend.append(
        "UserName",
        formData.UserName.trim()
      );

      formDataToSend.append(
        "Comment",
        formData.Comment.trim()
      );

      formDataToSend.append(
        "Rating",
        String(formData.Rating)
      );

      // Send the actual image file, not its filename
      if (selectedImage) {
        formDataToSend.append(
          "UserImage",
          selectedImage
        );
      }

      const isEditing = editingId !== null;

      const response = await fetch(
        isEditing
          ? `${API_URL}/${editingId}`
          : API_URL,
        {
          method: isEditing ? "PUT" : "POST",
          headers: {
            ...(token
              ? { Authorization: `Bearer ${token}` }
              : {}),
          },
          body: formDataToSend,
        }
      );

      if (!response.ok) {
        const message = await response.text();
        throw new Error(message || "Unable to save review.");
      }

      setIsModalOpen(false);
      setEditingId(null);
      setSelectedImage(null);

      setFormData({
        UserName: "",
        UserImagePath: "",
        Comment: "",
        Rating: 5,
      });

      await fetchReviews();
    } catch (err) {
      console.error("Review Save Error:", err);

      setError(
        err instanceof Error
          ? err.message
          : "Something went wrong."
      );
    } finally {
      setLoading(false);
    }
  };

  // DELETE Review
  const handleDelete = async (id: number) => {
    const confirmDelete = window.confirm(
      "Are you sure you want to delete this review?"
    );

    if (!confirmDelete) return;

    try {
      const token = localStorage.getItem("token");

      const response = await fetch(`${API_URL}/${id}`, {
        method: "DELETE",
        headers: {
          ...(token
            ? { Authorization: `Bearer ${token}` }
            : {}),
        },
      });

      if (!response.ok) {
        const message = await response.text();
        throw new Error(message || "Unable to delete review.");
      }

      await fetchReviews();
    } catch (err) {
      console.error("Review Delete Error:", err);

      alert(
        err instanceof Error
          ? err.message
          : "Unable to delete review."
      );
    }
  };

  const closeModal = () => {
    setIsModalOpen(false);
    setEditingId(null);
    setSelectedImage(null);
    setError("");
  };

  return (
    <section className="reviews-section" id="review">

      {/* SECTION HEADING */}
      <div className="reviews-heading">
        <h1 className="reviews-outline">
          REVIEWS
        </h1>

        <h2 className="reviews-subtitle">
          What People Says
        </h2>

        {isAdmin && (
          <button
            type="button"
            className="review-admin-add"
            onClick={handleAdd}
            title="Add Review"
          >
            <Plus size={22} />
          </button>
        )}
      </div>

      {/* ERROR MESSAGE */}
      {error && !isModalOpen && (
        <p className="review-form-error">
          {error}
        </p>
      )}

      {/* REVIEW SLIDER */}
      <Swiper
        className="reviews-slider"
        modules={[Pagination, Autoplay]}
        slidesPerView={2}
        slidesPerGroup={1}
        spaceBetween={20}
        loop={reviews.length > 1}
        speed={800}
        grabCursor={true}
        watchOverflow={true}
        autoplay={{
          delay: 3000,
          disableOnInteraction: false,
          pauseOnMouseEnter: true,
        }}
        pagination={{
          clickable: true,
        }}
        breakpoints={{
          0: {
            slidesPerView: 1,
            slidesPerGroup: 1,
            spaceBetween: 15,
          },
          650: {
            slidesPerView: 2,
            slidesPerGroup: 1,
            spaceBetween: 20,
          },
        }}
      >
        {reviews.map((review) => (
          <SwiperSlide key={review.id}>
            <div className="review-card">

              <Quote className="review-quote-left" />
              <Quote className="review-quote-right" />

              {/* ADMIN EDIT AND DELETE */}
              {isAdmin && (
                <div className="review-admin-actions">
                  <button
                    type="button"
                    className="review-edit-icon"
                    onClick={() => handleEdit(review)}
                    title="Edit Review"
                  >
                    <Pencil size={16} />
                  </button>

                  <button
                    type="button"
                    className="review-delete-icon"
                    onClick={() => handleDelete(review.id)}
                    title="Delete Review"
                  >
                    <Trash2 size={16} />
                  </button>
                </div>
              )}

              <div className="review-content">

                {/* CUSTOMER IMAGE */}
                <img
                  src={getReviewImage(review.image)}
                  alt={review.name}
                  className="review-image"
                  onError={(e) => {
                    e.currentTarget.src = "/placeholder.png";
                  }}
                />

                {/* STAR RATING */}
                <div className="review-stars">
                  {[1, 2, 3, 4, 5].map((star) => (
                    <Star
                      key={star}
                      size={15}
                      strokeWidth={2}
                      fill={
                        star <= review.rating
                          ? "currentColor"
                          : "none"
                      }
                    />
                  ))}
                </div>

                {/* REVIEW TEXT */}
                <p className="review-text">
                  {review.review}
                </p>

                {/* CUSTOMER NAME */}
                <h3 className="review-name">
                  {review.name}
                </h3>

                <span className="review-customer">
                  Satisfied Client
                </span>

              </div>
            </div>
          </SwiperSlide>
        ))}
      </Swiper>

      {/* ADD / EDIT REVIEW MODAL */}
      {isAdmin && isModalOpen && (
        <div
          className="review-modal-overlay"
          onClick={closeModal}
        >
          <div
            className="review-modal"
            onClick={(e) => e.stopPropagation()}
          >

            {/* MODAL HEADER */}
            <div className="review-modal-header">
              <h2>
                {editingId !== null
                  ? "Edit Review"
                  : "Add Review"}
              </h2>

              <button
                type="button"
                className="review-modal-close"
                onClick={closeModal}
              >
                <X size={22} />
              </button>
            </div>

            {/* REVIEW FORM */}
            <form onSubmit={handleSave}>

              {/* CUSTOMER NAME */}
              <div className="review-form-group">
                <label>Customer Name</label>

                <input
                  type="text"
                  value={formData.UserName}
                  onChange={(e) =>
                    setFormData({
                      ...formData,
                      UserName: e.target.value,
                    })
                  }
                  placeholder="Enter customer name"
                  required
                />
              </div>

              {/* CUSTOMER IMAGE UPLOAD */}
              <div className="review-form-group">
                <label>Customer Image</label>

                <input
                  type="file"
                  accept="image/*"
                  onChange={handleImageChange}
                  required={editingId === null}
                />

                <small>
                  {editingId !== null
                    ? "Select a new image only if you want to replace the existing image."
                    : "Select a customer image to upload."}
                </small>

                {/* IMAGE PREVIEW */}
                {(selectedImagePreview || formData.UserImagePath) && (
                  <img
                    src={
                      selectedImagePreview ||
                      getReviewImage(formData.UserImagePath)
                    }
                    alt="Customer preview"
                    className="review-image-preview"
                    onError={(e) => {
                      e.currentTarget.src = "/placeholder.png";
                    }}
                  />
                )}
              </div>

              {/* COMMENT */}
              <div className="review-form-group">
                <label>Comment</label>

                <textarea
                  value={formData.Comment}
                  onChange={(e) =>
                    setFormData({
                      ...formData,
                      Comment: e.target.value,
                    })
                  }
                  placeholder="Enter customer review"
                  rows={4}
                  required
                />
              </div>

              {/* RATING */}
              <div className="review-form-group">
                <label>Rating</label>

                <select
                  value={formData.Rating}
                  onChange={(e) =>
                    setFormData({
                      ...formData,
                      Rating: Number(e.target.value),
                    })
                  }
                >
                  {[1, 2, 3, 4, 5].map((rating) => (
                    <option key={rating} value={rating}>
                      {rating} Star{rating > 1 ? "s" : ""}
                    </option>
                  ))}
                </select>
              </div>

              {/* ERROR */}
              {error && (
                <p className="review-form-error">
                  {error}
                </p>
              )}

              {/* BUTTONS */}
              <div className="review-form-buttons">
                <button
                  type="button"
                  className="review-cancel-btn"
                  onClick={closeModal}
                >
                  Cancel
                </button>

                <button
                  type="submit"
                  className="review-save-btn"
                  disabled={loading}
                >
                  {loading
                    ? "Saving..."
                    : editingId !== null
                      ? "Update Review"
                      : "Add Review"}
                </button>
              </div>

            </form>
          </div>
        </div>
      )}

    </section>
  );
}

export default Reviews;
