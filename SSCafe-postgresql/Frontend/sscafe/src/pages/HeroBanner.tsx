
import { useEffect, useState, type ChangeEvent } from "react";
import { Plus, Pencil, Trash2, X } from "lucide-react";
import "./HeroBanner.css";

// OLD LOCAL API URL (kept for reference)
// const API_URL = "https://localhost:5000/gatewaymenu/HeroBanner";

// NEW RENDER API URL
const API_BASE_URL =
  import.meta.env.VITE_API_BASE_URL ||
  "https://ss-cafemainapi.onrender.com";

const API_URL = `${API_BASE_URL}/gatewaymenu/HeroBanner`;

// Automatically load all images from src/assets and its subfolders
const assetFiles = import.meta.glob(
  "/src/assets/**/*.{png,jpg,jpeg,webp,gif,svg,avif,bmp}",
  {
    eager: true,
    query: "?url",
    import: "default",
  }
) as Record<string, string>;

// Create a global lookup using image filenames
const assetMap: Record<string, string> = {};

Object.entries(assetFiles).forEach(([path, url]) => {
  const relativePath = path.replace(/^\/src\/assets\//, "");

  assetMap[relativePath.toLowerCase()] = url;

  const fileName = relativePath.split("/").pop()?.toLowerCase();

  if (fileName) {
    assetMap[fileName] = url;
  }
});

// Resolve an image filename or S3 URL
function getImageUrl(fileName: string) {
  if (!fileName) return "";

  if (
    fileName.startsWith("http://") ||
    fileName.startsWith("https://")
  ) {
    return fileName;
  }

  const cleanPath = fileName.replace(/^\/+/, "").replace(/\\/g, "/");

  return (
    assetMap[cleanPath.toLowerCase()] ||
    assetMap[cleanPath.split("/").pop()?.toLowerCase() || ""] ||
    ""
  );
}

interface HeroBannerData {
  id: number;
  title: string;
  description: string;
  bgImagePath: string;
  imagePath1: string;
  imagePath2: string;
  imagePath3: string;
}

const emptyForm: HeroBannerData = {
  id: 0,
  title: "",
  description: "",
  bgImagePath: "",
  imagePath1: "",
  imagePath2: "",
  imagePath3: "",
};

function HeroBanner() {
  const [activeImage, setActiveImage] = useState(0);

  const [heroData, setHeroData] = useState<HeroBannerData | null>(null);

  const [userRole, setUserRole] = useState(
    () => localStorage.getItem("role") || ""
  );

  const [showModal, setShowModal] = useState(false);
  const [editing, setEditing] = useState(false);
  const [formData, setFormData] = useState<HeroBannerData>(emptyForm);

  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");

  // Selected image files
  const [bgImage, setBgImage] = useState<File | null>(null);
  const [image1, setImage1] = useState<File | null>(null);
  const [image2, setImage2] = useState<File | null>(null);
  const [image3, setImage3] = useState<File | null>(null);

  const isAdmin = userRole.trim().toLowerCase() === "admin";

  // Clear selected image files
  const clearSelectedImages = () => {
    setBgImage(null);
    setImage1(null);
    setImage2(null);
    setImage3(null);
  };

  // Check login and logout
  useEffect(() => {
    const updateRole = () => {
      setUserRole(localStorage.getItem("role") || "");
    };

    window.addEventListener("authChanged", updateRole);
    window.addEventListener("storage", updateRole);

    return () => {
      window.removeEventListener("authChanged", updateRole);
      window.removeEventListener("storage", updateRole);
    };
  }, []);

  // GET Hero Banner
  const fetchHeroBanner = async () => {
    try {
      const response = await fetch(API_URL);

      if (!response.ok) {
        throw new Error("Failed to fetch Hero Banner");
      }

      const result = await response.json();

      const data = Array.isArray(result)
        ? result[0]
        : result.data
          ? Array.isArray(result.data)
            ? result.data[0]
            : result.data
          : result;

      if (!data) {
        setHeroData(null);
        return;
      }

      setHeroData({
        id: data.Id ?? data.id,
        title: data.Title ?? data.title ?? "",
        description: data.Description ?? data.description ?? "",
        bgImagePath: data.BgImagePath ?? data.bgImagePath ?? "",
        imagePath1: data.ImagePath1 ?? data.imagePath1 ?? "",
        imagePath2: data.ImagePath2 ?? data.imagePath2 ?? "",
        imagePath3: data.ImagePath3 ?? data.imagePath3 ?? "",
      });
    } catch (err) {
      console.error("Hero Banner API Error:", err);
    }
  };

  useEffect(() => {
    fetchHeroBanner();
  }, []);

  // Open Add Form
  const handleAdd = () => {
    setEditing(false);
    setFormData(emptyForm);
    clearSelectedImages();
    setError("");
    setShowModal(true);
  };

  // Open Edit Form
  const handleEdit = () => {
    if (!heroData) return;

    setEditing(true);
    setFormData({ ...heroData });
    clearSelectedImages();
    setError("");
    setShowModal(true);
  };

  // Handle text input changes
  const handleChange = (
    e: ChangeEvent<HTMLInputElement | HTMLTextAreaElement>
  ) => {
    setFormData({
      ...formData,
      [e.target.name]: e.target.value,
    });
  };

  // POST / PUT Hero Banner using multipart/form-data
  const handleSave = async () => {
    if (!formData.title.trim() || !formData.description.trim()) {
      setError("Please enter the title and description.");
      return;
    }

    // New banner requires all four images
    if (
      !editing &&
      (!bgImage || !image1 || !image2 || !image3)
    ) {
      setError("Please select all four images.");
      return;
    }

    try {
      setLoading(true);
      setError("");

      const token = localStorage.getItem("token");

      const payload = new FormData();

      payload.append("Id", editing ? String(formData.id) : "0");
      payload.append("Title", formData.title);
      payload.append("Description", formData.description);

      // Append only newly selected images.
      // If editing and no new image is selected,
      // the backend should retain the existing S3 URL.
      if (bgImage) {
        payload.append("BgImage", bgImage);
      }

      if (image1) {
        payload.append("Image1", image1);
      }

      if (image2) {
        payload.append("Image2", image2);
      }

      if (image3) {
        payload.append("Image3", image3);
      }

      const response = await fetch(
        editing ? `${API_URL}/${formData.id}` : API_URL,
        {
          method: editing ? "PUT" : "POST",
          headers: {
            ...(token ? { Authorization: `Bearer ${token}` } : {}),
          },
          body: payload,
        }
      );

      if (!response.ok) {
        const message = await response.text();
        throw new Error(message || "Unable to save Hero Banner");
      }

      setShowModal(false);
      clearSelectedImages();

      await fetchHeroBanner();
      setActiveImage(0);
    } catch (err) {
      console.error("Save Hero Banner Error:", err);

      setError(
        err instanceof Error
          ? err.message
          : "Something went wrong."
      );
    } finally {
      setLoading(false);
    }
  };

  // DELETE Hero Banner
  const handleDelete = async () => {
    if (!heroData) return;

    if (!window.confirm("Are you sure you want to delete this Hero Banner?")) {
      return;
    }

    try {
      const token = localStorage.getItem("token");

      const response = await fetch(`${API_URL}/${heroData.id}`, {
        method: "DELETE",
        headers: {
          ...(token ? { Authorization: `Bearer ${token}` } : {}),
        },
      });

      if (!response.ok) {
        const message = await response.text();
        throw new Error(message || "Failed to delete Hero Banner");
      }

      setHeroData(null);
      setActiveImage(0);
    } catch (err) {
      alert(
        err instanceof Error
          ? err.message
          : "Delete failed"
      );
    }
  };

  // Admin Form
  const renderModal = () => (
    <div className="hero-modal-overlay">
      <div className="hero-modal">
        <div className="hero-modal-header">
          <h2>{editing ? "Update Hero Banner" : "Add Hero Banner"}</h2>

          <button
            className="hero-modal-close"
            onClick={() => setShowModal(false)}
            type="button"
          >
            <X />
          </button>
        </div>

        <div className="hero-form">
          <label>Title</label>
          <input
            name="title"
            value={formData.title}
            onChange={handleChange}
            placeholder="Enter title"
          />

          <label>Description</label>
          <textarea
            name="description"
            value={formData.description}
            onChange={handleChange}
            placeholder="Enter description"
            rows={4}
          />

          <label>Background Image</label>
          <input
            type="file"
            accept="image/*"
            onChange={(e) =>
              setBgImage(e.target.files?.[0] || null)
            }
          />

          {editing && formData.bgImagePath && (
            <p>Current image: {formData.bgImagePath.split("/").pop()}</p>
          )}

          <label>Coffee Image 1</label>
          <input
            type="file"
            accept="image/*"
            onChange={(e) =>
              setImage1(e.target.files?.[0] || null)
            }
          />

          {editing && formData.imagePath1 && (
            <p>Current image: {formData.imagePath1.split("/").pop()}</p>
          )}

          <label>Coffee Image 2</label>
          <input
            type="file"
            accept="image/*"
            onChange={(e) =>
              setImage2(e.target.files?.[0] || null)
            }
          />

          {editing && formData.imagePath2 && (
            <p>Current image: {formData.imagePath2.split("/").pop()}</p>
          )}

          <label>Coffee Image 3</label>
          <input
            type="file"
            accept="image/*"
            onChange={(e) =>
              setImage3(e.target.files?.[0] || null)
            }
          />

          {editing && formData.imagePath3 && (
            <p>Current image: {formData.imagePath3.split("/").pop()}</p>
          )}

          {error && <p className="hero-form-error">{error}</p>}

          <div className="hero-form-buttons">
            <button
              className="hero-cancel-btn"
              type="button"
              onClick={() => setShowModal(false)}
            >
              Cancel
            </button>

            <button
              className="hero-save-btn"
              type="button"
              onClick={handleSave}
              disabled={loading}
            >
              {loading
                ? "Saving..."
                : editing
                  ? "Update"
                  : "Add"}
            </button>
          </div>
        </div>
      </div>
    </div>
  );

  // No existing banner: Admin can add one
  if (!heroData) {
    return (
      <>
        {isAdmin && (
          <button
            className="hero-admin-add"
            onClick={handleAdd}
            title="Add Hero Banner"
            type="button"
          >
            <Plus size={22} />
          </button>
        )}

        {showModal && isAdmin && renderModal()}
      </>
    );
  }

  const coffeeImages = [
    {
      image: getImageUrl(heroData.imagePath1),
      name: "Coffee Image 1",
    },
    {
      image: getImageUrl(heroData.imagePath2),
      name: "Coffee Image 2",
    },
    {
      image: getImageUrl(heroData.imagePath3),
      name: "Coffee Image 3",
    },
  ].filter((coffee) => coffee.image);

  if (coffeeImages.length === 0) return null;

  return (
    <section className="hero" id="home">
      {/* Background Image */}
      <div
        className="hero-background"
        style={{
          backgroundImage: heroData.bgImagePath
            ? `linear-gradient(90deg, rgba(255,255,255,0.94), rgba(255,255,255,0.65)), url("${getImageUrl(heroData.bgImagePath)}")`
            : "none",
        }}
      ></div>

      {/* Admin Add, Edit and Delete Icons */}
      {isAdmin && (
        <div className="hero-admin-actions">
          <button
            className="hero-edit-icon"
            onClick={handleEdit}
            title="Edit Hero Banner"
            type="button"
          >
            <Pencil size={19} />
          </button>

          <button
            className="hero-delete-icon"
            onClick={handleDelete}
            title="Delete Hero Banner"
            type="button"
          >
            <Trash2 size={19} />
          </button>
        </div>
      )}

      <div className="hero-container">
        {/* Left Content */}
        <div className="hero-content">
          <h1>{heroData.title}</h1>

          <p>{heroData.description}</p>

          <a href="#menu" className="hero-btn">
            Buy One Now
          </a>
        </div>

        {/* Right Coffee Image */}
        <div className="hero-image-container">
          <img
            src={coffeeImages[activeImage]?.image}
            alt={coffeeImages[activeImage]?.name || "Coffee"}
            className="hero-main-image"
          />

          {/* Three Coffee Image Selectors */}
          <div className="hero-image-selectors">
            {coffeeImages.map((coffee, index) => (
              <button
                key={index}
                className={
                  activeImage === index
                    ? "hero-selector active"
                    : "hero-selector"
                }
                onClick={() => setActiveImage(index)}
                aria-label={`Show ${coffee.name}`}
                type="button"
              >
                <img src={coffee.image} alt="" />
              </button>
            ))}
          </div>
        </div>
      </div>

      {showModal && isAdmin && renderModal()}
    </section>
  );
}

export default HeroBanner;
