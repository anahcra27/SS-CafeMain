
import { useEffect, useState } from "react";
import type { FC, FormEvent, ChangeEvent } from "react";
import { Plus, Pencil, Trash2, X } from "lucide-react";
import "./OurMenu.css";

interface MenuItem {
  id: number;
  image: string;
  name: string;
  description: string;
  price: number;
}

interface MenuForm {
  MenuTitle: string;
  Description: string;
  Price: string;
}

const API_BASE_URL =
  import.meta.env.VITE_API_BASE_URL ||
  "https://ss-cafemainapi.onrender.com";

// OLD LOCAL API URL (kept for reference)
// const MENU_ITEM_API = "https://localhost:5000/gatewaymenu/Menu";

const MENU_ITEM_API = `${API_BASE_URL}/gatewaymenu/Menu`;

const getImageUrl = (imagePath: string): string => {
  if (!imagePath) return "/placeholder.png";

  if (
    imagePath.startsWith("http://") ||
    imagePath.startsWith("https://") ||
    imagePath.startsWith("/")
  ) {
    return imagePath;
  }

  return "/placeholder.png";
};

const getArray = (result: any): any[] => {
  const data =
    result?.data ??
    result?.Data ??
    result?.items ??
    result?.Items ??
    result;

  return Array.isArray(data) ? data : [];
};

const getTokenHeaders = () => {
  const token = localStorage.getItem("token");

  return {
    ...(token ? { Authorization: `Bearer ${token}` } : {}),
  };
};

const emptyForm: MenuForm = {
  MenuTitle: "",
  Description: "",
  Price: "",
};

const OurMenu: FC = () => {
  const [menuItems, setMenuItems] = useState<MenuItem[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  const [userRole, setUserRole] = useState(
    () => localStorage.getItem("role") || ""
  );

  const [isModalOpen, setIsModalOpen] = useState(false);
  const [editingId, setEditingId] = useState<number | null>(null);
  const [formData, setFormData] = useState<MenuForm>(emptyForm);
  const [saving, setSaving] = useState(false);

  // Actual image selected from computer
  const [selectedImage, setSelectedImage] = useState<File | null>(null);

  // Image preview
  const [previewUrl, setPreviewUrl] = useState("");

  const isAdmin = userRole.trim().toLowerCase() === "admin";

  // Update role after login/logout
  useEffect(() => {
    const updateRole = () => {
      setUserRole(localStorage.getItem("role") || "");
    };

    window.addEventListener("authChanged", updateRole);
    window.addEventListener("storage", updateRole);

    updateRole();

    return () => {
      window.removeEventListener("authChanged", updateRole);
      window.removeEventListener("storage", updateRole);
    };
  }, []);

  // Manage selected image preview URL
  useEffect(() => {
    if (!selectedImage) {
      setPreviewUrl("");
      return;
    }

    const objectUrl = URL.createObjectURL(selectedImage);
    setPreviewUrl(objectUrl);

    return () => {
      URL.revokeObjectURL(objectUrl);
    };
  }, [selectedImage]);

  // Fetch menu items
  const fetchMenuItems = async () => {
    const response = await fetch(MENU_ITEM_API, {
      method: "GET",
      headers: getTokenHeaders(),
    });

    if (!response.ok) {
      throw new Error("Failed to fetch menu items.");
    }

    const result = await response.json();
    const data = getArray(result);

    const formattedItems: MenuItem[] = data.map((item: any) => ({
      id: Number(
        item.MenuItemId ??
        item.menuItemId ??
        item.MenuId ??
        item.menuId ??
        item.Id ??
        item.id
      ),

      image:
        item.ImagePath ??
        item.imagePath ??
        item.image ??
        "",

      name:
        item.MenuTitle ??
        item.menuTitle ??
        item.ItemName ??
        item.itemName ??
        item.Name ??
        item.name ??
        "",

      description:
        item.Description ??
        item.description ??
        "",

      price: Number(item.Price ?? item.price ?? 0),
    }));

    setMenuItems(formattedItems);
  };

  // Fetch menu data
  const fetchMenuData = async () => {
    try {
      setLoading(true);
      setError("");

      await fetchMenuItems();
    } catch (err) {
      console.error("Menu fetch error:", err);

      setError(
        err instanceof Error
          ? err.message
          : "Something went wrong."
      );
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchMenuData();
  }, []);

  // Reset form and image
  const resetForm = () => {
    setFormData(emptyForm);
    setSelectedImage(null);
    setEditingId(null);
  };

  // Open Add popup
  const handleAdd = () => {
    resetForm();
    setIsModalOpen(true);
  };

  // Open Edit popup
  const handleEdit = (item: MenuItem) => {
    setEditingId(item.id);

    setFormData({
      MenuTitle: item.name,
      Description: item.description,
      Price: String(item.price),
    });

    // No new image selected initially.
    // Backend retains the existing S3 image.
    setSelectedImage(null);

    setIsModalOpen(true);
  };

  // Handle text changes
  const handleChange = (
    e: ChangeEvent<HTMLInputElement | HTMLTextAreaElement>
  ) => {
    const { name, value } = e.target;

    setFormData((previous) => ({
      ...previous,
      [name]: value,
    }));
  };

  // Handle image selection
  const handleImageChange = (
    e: ChangeEvent<HTMLInputElement>
  ) => {
    const file = e.target.files?.[0] || null;
    setSelectedImage(file);
  };

  // Add or Update Menu Item
  const handleSubmit = async (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();

    if (!isAdmin) return;

    if (!formData.MenuTitle.trim() || !formData.Description.trim()) {
      alert("Please enter the menu title and description.");
      return;
    }

    if (formData.Price === "" || Number(formData.Price) < 0) {
      alert("Please enter a valid price.");
      return;
    }

    // New menu item requires an image
    if (editingId === null && !selectedImage) {
      alert("Please select a menu image.");
      return;
    }

    try {
      setSaving(true);

      const isEditing = editingId !== null;

      const payload = new FormData();

      payload.append("MenuTitle", formData.MenuTitle);
      payload.append("Description", formData.Description);
      payload.append("Price", String(Number(formData.Price)));

      // Append image only if user selected a new image
      if (selectedImage) {
        payload.append("Image", selectedImage);
      }

      const response = await fetch(
        isEditing
          ? `${MENU_ITEM_API}/${editingId}`
          : MENU_ITEM_API,
        {
          method: isEditing ? "PUT" : "POST",
          headers: getTokenHeaders(),
          body: payload,
        }
      );

      if (!response.ok) {
        const message = await response.text();

        throw new Error(
          message || "Unable to save menu item."
        );
      }

      setIsModalOpen(false);
      resetForm();

      await fetchMenuData();

    } catch (err) {
      console.error("Menu save error:", err);

      alert(
        err instanceof Error
          ? err.message
          : "Unable to save menu item."
      );
    } finally {
      setSaving(false);
    }
  };

  // Delete menu item
  const handleDelete = async (id: number) => {
    if (!isAdmin) return;

    const confirmed = window.confirm(
      "Are you sure you want to delete this menu item?"
    );

    if (!confirmed) return;

    try {
      const response = await fetch(`${MENU_ITEM_API}/${id}`, {
        method: "DELETE",
        headers: getTokenHeaders(),
      });

      if (!response.ok) {
        const message = await response.text();

        throw new Error(
          message || "Unable to delete menu item."
        );
      }

      await fetchMenuData();

    } catch (err) {
      console.error("Menu delete error:", err);

      alert(
        err instanceof Error
          ? err.message
          : "Unable to delete menu item."
      );
    }
  };

  // Close popup
  const closeModal = () => {
    setIsModalOpen(false);
    resetForm();
  };

  return (
    <section className="menu-section" id="menu">

      {/* Section Heading */}
      <div className="menu-heading">
        <span>OUR MENU</span>
        <h2>Popular Menu</h2>

        {isAdmin && (
          <button
            type="button"
            className="menu-admin-add"
            onClick={handleAdd}
            title="Add Menu"
          >
            <Plus size={22} />
          </button>
        )}
      </div>

      {/* Dynamic Menu Items */}
      <div className="menu-container">

        {loading && (
          <p className="menu-status">
            Loading menu items...
          </p>
        )}

        {!loading && error && (
          <p className="menu-status">
            {error}
          </p>
        )}

        {!loading && !error && menuItems.length === 0 && (
          <p className="menu-status">
            No menu items available.
          </p>
        )}

        {!loading &&
          !error &&
          menuItems.map((item) => (
            <div className="menu-card" key={item.id}>

              <span className="menu-corner top-left"></span>
              <span className="menu-corner top-right"></span>
              <span className="menu-corner bottom-left"></span>
              <span className="menu-corner bottom-right"></span>

              {isAdmin && (
                <div className="menu-admin-actions">

                  <button
                    type="button"
                    className="menu-edit-icon"
                    onClick={() => handleEdit(item)}
                    title="Edit Menu"
                  >
                    <Pencil size={16} />
                  </button>

                  <button
                    type="button"
                    className="menu-delete-icon"
                    onClick={() => handleDelete(item.id)}
                    title="Delete Menu"
                  >
                    <Trash2 size={16} />
                  </button>

                </div>
              )}

              <div className="menu-image">
                <img
                  src={getImageUrl(item.image)}
                  alt={item.name}
                  onError={(e) => {
                    e.currentTarget.src = "/placeholder.png";
                  }}
                />
              </div>

              <div className="menu-details">
                <h3>{item.name}</h3>

                <p>{item.description}</p>

                <div className="menu-price">
                  ₹{item.price.toFixed(2)}
                </div>
              </div>

            </div>
          ))}

      </div>

      {/* Add / Edit Popup */}
      {isAdmin && isModalOpen && (
        <div
          className="menu-modal-overlay"
          onClick={closeModal}
        >
          <div
            className="menu-modal"
            onClick={(e) => e.stopPropagation()}
          >

            <div className="menu-modal-header">
              <h2>
                {editingId !== null
                  ? "Edit Menu Item"
                  : "Add Menu Item"}
              </h2>

              <button
                type="button"
                className="close-menu-modal"
                onClick={closeModal}
              >
                <X size={20} />
              </button>
            </div>

            <form onSubmit={handleSubmit}>

              <div className="menu-form-group">
                <label>Menu Title</label>

                <input
                  type="text"
                  name="MenuTitle"
                  value={formData.MenuTitle}
                  onChange={handleChange}
                  placeholder="Enter menu title"
                  required
                />
              </div>

              <div className="menu-form-group">
                <label>Description</label>

                <textarea
                  name="Description"
                  value={formData.Description}
                  onChange={handleChange}
                  placeholder="Enter description"
                  required
                />
              </div>

              <div className="menu-form-group">
                <label>Price</label>

                <input
                  type="number"
                  name="Price"
                  value={formData.Price}
                  onChange={handleChange}
                  placeholder="Enter price"
                  min="0"
                  step="0.01"
                  required
                />
              </div>

              <div className="menu-form-group">
                <label>Select Menu Image</label>

                <input
                  type="file"
                  accept="image/*"
                  onChange={handleImageChange}
                  required={editingId === null}
                />
              </div>

              {/* Show selected image preview */}
              {previewUrl && (
                <div className="menu-preview">
                  <img
                    src={previewUrl}
                    alt="Selected menu preview"
                  />
                </div>
              )}

              {/* Show existing image when editing */}
              {!selectedImage &&
                editingId !== null &&
                menuItems.find((item) => item.id === editingId)?.image && (
                  <div className="menu-preview">
                    <img
                      src={getImageUrl(
                        menuItems.find((item) => item.id === editingId)?.image || ""
                      )}
                      alt="Current menu"
                    />
                  </div>
                )}

              <div className="menu-form-buttons">

                <button
                  type="button"
                  className="cancel-menu-btn"
                  onClick={closeModal}
                >
                  Cancel
                </button>

                <button
                  type="submit"
                  className="save-menu-btn"
                  disabled={saving}
                >
                  {saving
                    ? "Saving..."
                    : editingId !== null
                      ? "Update Menu"
                      : "Save Menu"}
                </button>

              </div>

            </form>
          </div>
        </div>
      )}

    </section>
  );
};

export default OurMenu;
