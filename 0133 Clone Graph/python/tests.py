from main import Node, Solution


def make_graph(neighbors):
    """Builds a graph from LeetCode's format, and returns every node in order"""
    nodes = [Node(i + 1) for i in range(len(neighbors))]
    for node, values in zip(nodes, neighbors):
        node.neighbors = [nodes[value - 1] for value in values]
    return nodes


def check(neighbors):
    """The copy has to be connected the same way, without using any of the original nodes"""
    nodes = make_graph(neighbors)
    copy = Solution().cloneGraph(nodes[0] if nodes else None)
    if not nodes:
        assert copy is None
        return

    assert copy is not None
    assert copy.val == 1
    found = {copy.val: copy}
    to_check = [copy]
    for node in to_check:
        assert all(node is not original for original in nodes), "Used an original node"
        assert [neighbor.val for neighbor in node.neighbors] == neighbors[node.val - 1]
        for neighbor in node.neighbors:
            if neighbor.val not in found:
                found[neighbor.val] = neighbor
                to_check.append(neighbor)
            assert found[neighbor.val] is neighbor, "Copied the same node twice"
    assert len(found) == len(nodes)


def test_examples():
    check([[2, 4], [1, 3], [2, 4], [1, 3]])
    check([[]])  # One node with no neighbors
    check([])  # No nodes


def test_edges():
    check([[2], [1]])
    check([[2, 3], [1, 3], [1, 2]])
    check([[2], [1, 3], [2, 4], [3]])  # A line


def test_more_edges():
    check([[2, 3, 4], [1], [1], [1]])  # All connected to the first one


def test_biggest():
    # 100 nodes in one big circle, the most LeetCode allows
    node = [[(i + 99) % 100 + 1, (i + 1) % 100 + 1] for i in range(100)]
    check(node)
